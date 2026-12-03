import os
import numpy as np
import pandas as pd
import matplotlib.pyplot as plt

CSV_PATH = "LoggedMetrics.csv"
OUT_DIR = "figures"

df = pd.read_csv(CSV_PATH)
df.columns = df.columns.str.strip().str.lstrip("~")
df = df.loc[:, ~df.columns.str.startswith("Unnamed")]
os.makedirs(OUT_DIR, exist_ok=True)

BASELINE = "SinglePoint"
LAST_N = 10
HUNTER_FUNCTION = "huntingMachine"
PREY_FUNCTION = "effectiveHealthTimesFood"
CROSSOVER = None

PREY_FN = "prey fitness function"
HUNTER_FN = "hunter fitness function"
PREY_CX = "prey crossover method"
HUNTER_CX = "hunter crossover method"

for c in (PREY_FN, HUNTER_FN, PREY_CX, HUNTER_CX):
    df[c] = df[c].astype(str).str.strip()

# one label per crossover pair, a single name when prey and hunter share the method
df["condition"] = np.where(df[PREY_CX] == df[HUNTER_CX], df[PREY_CX], df[PREY_CX] + " / " + df[HUNTER_CX])

# repeats are rows that share condition, functions and generation
if "repeat" not in df.columns:
    df["repeat"] = df.groupby(["condition", PREY_FN, HUNTER_FN, "generation"]).cumcount()

# full keeps every fitness function for the fitness function chart
full = df.copy()
if CROSSOVER is not None:
    full = full[full["condition"] == CROSSOVER]
if HUNTER_FUNCTION is not None:
    df = df[df[HUNTER_FN] == HUNTER_FUNCTION]
if PREY_FUNCTION is not None:
    df = df[df[PREY_FN] == PREY_FUNCTION]

conditions = list(df["condition"].unique())
baseline = BASELINE if BASELINE in conditions else conditions[0]
base_df = df[df["condition"] == baseline]


def agg(data, col):
    # mean and sd per generation, sd is 0 when there is one run
    s = data.groupby("generation")[col].agg(["mean", "std"]).fillna(0)
    return s.index.to_numpy(), s["mean"].to_numpy(), s["std"].to_numpy()


def save(fig, name):
    fig.tight_layout()
    fig.savefig(os.path.join(OUT_DIR, name), dpi=150)


def line_band(ax, col, title, ylabel):
    # one line per condition with a band of one sd
    for c in conditions:
        x, m, s = agg(df[df["condition"] == c], col)
        ax.plot(x, m, label=c)
        ax.fill_between(x, m - s, m + s, alpha=0.2)
    ax.set_title(title)
    ax.set_xlabel("Generation")
    ax.set_ylabel(ylabel)
    ax.legend()
    ax.grid(alpha=0.3)


fig, axes = plt.subplots(1, 2, figsize=(13, 5))
line_band(axes[0], "mean prey eaten", "Hunters: mean prey eaten", "Mean prey eaten per hunter")
line_band(axes[1], "mean berries eaten", "Prey: mean berries eaten", "Mean berries eaten per prey")
save(fig, "learning_curves.png")

# one coevolution chart per condition
for c in conditions:
    sub = df[df["condition"] == c]
    fig, ax1 = plt.subplots(figsize=(9, 5))
    x, hm, _ = agg(sub, "mean prey eaten")
    _, ps, _ = agg(sub, "prey survival rate")
    l1 = ax1.plot(x, hm, color="tab:red", label="Hunter mean prey eaten")
    ax1.set_xlabel("Generation")
    ax1.set_ylabel("Hunter mean prey eaten", color="tab:red")
    ax2 = ax1.twinx()
    l2 = ax2.plot(x, ps, color="tab:blue", label="Prey survival rate")
    ax2.set_ylabel("Prey survival rate", color="tab:blue")
    ax1.legend(l1 + l2, [l.get_label() for l in l1 + l2], loc="best")
    ax1.set_title(f"Coevolution ({c})")
    ax1.grid(alpha=0.3)
    safe = "".join(ch if ch.isalnum() else "_" for ch in c)
    save(fig, f"coevolution_{safe}.png")

last_gen = df["generation"].max()
final_df = df[df["generation"] > last_gen - LAST_N]
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
for ax, (col, title) in zip(axes, [("mean prey eaten", "Hunters: mean prey eaten"), ("mean berries eaten", "Prey: mean berries eaten")]):
    # one value per repeat for each crossover condition
    data = [final_df[final_df["condition"] == c].groupby("repeat")[col].mean().to_numpy() for c in conditions]
    ax.boxplot(data)
    for k, d in enumerate(data):
        ax.scatter([k + 1] * len(d), d, color="black", s=14, zorder=3)
    ax.set_xticks(range(1, len(conditions) + 1))
    ax.set_xticklabels(conditions)
    ax.set_title(f"{title}\nMean of last {LAST_N} generations, one point per repeat")
    ax.set_xlabel("Crossover method")
    ax.set_ylabel(col)
    ax.tick_params(axis="x", rotation=45)
    ax.grid(axis="y", alpha=0.3)
save(fig, "crossover_boxplot.png")

fig, axes = plt.subplots(1, 2, figsize=(13, 5))
line_band(axes[0], "prey population diversity", "Prey population diversity", "Diversity")
line_band(axes[1], "hunter population diversity", "Hunter population diversity", "Diversity")
save(fig, "diversity_over_generations.png")

pairs = [
    ("prey population diversity", "mean berries eaten", "Prey"),
    ("hunter population diversity", "mean prey eaten", "Hunters"),
]
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
for ax, (xc, yc, label) in zip(axes, pairs):
    # colour by generation for one condition, by condition otherwise
    if len(conditions) == 1:
        sc = ax.scatter(df[xc], df[yc], c=df["generation"], cmap="viridis", s=18)
        fig.colorbar(sc, ax=ax, label="Generation")
    else:
        for c in conditions:
            sub = df[df["condition"] == c]
            ax.scatter(sub[xc], sub[yc], s=18, alpha=0.7, label=c)
        ax.legend()
    ax.set_xlabel(xc)
    ax.set_ylabel(yc)
    ax.set_title(f"{label}: diversity vs performance")
    ax.grid(alpha=0.3)
save(fig, "diversity_vs_performance.png")

metrics = [
    ("mean prey eaten", "Hunters: mean prey eaten"),
    ("mean berries eaten", "Prey: mean berries eaten"),
]
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
for ax, (col, title) in zip(axes, metrics):
    series = {}
    for c in conditions:
        x, m, _ = agg(df[df["condition"] == c], col)
        series[c] = (x, m)
    # threshold is 90 percent of the range shared by all conditions, lo and hi are its bounds
    lo = min(m.min() for _, m in series.values())
    hi = max(m.max() for _, m in series.values())
    thr = lo + 0.9 * (hi - lo)
    gens = [x[np.argmax(m >= thr)] for x, m in series.values()]
    ax.bar([str(c) for c in series], gens)
    ax.set_title(f"{title}\nGenerations to reach {thr:.3g} (90% of observed range)")
    ax.set_ylabel("Generation")
    ax.grid(axis="y", alpha=0.3)
save(fig, "generations_to_threshold.png")

fig, axes = plt.subplots(1, 2, figsize=(13, 5))
for ax, p in zip(axes, ["prey", "hunter"]):
    # mx and mn are max and min fitness, sd is the logged fitness sd
    x, mean, _ = agg(base_df, f"mean {p} fitness")
    _, med, _ = agg(base_df, f"median {p} fitness")
    _, mx, _ = agg(base_df, f"max {p} fitness")
    _, mn, _ = agg(base_df, f"min {p} fitness")
    _, sd, _ = agg(base_df, f"{p} fitness standard deviation")
    ax.plot(x, mean, label="Mean")
    ax.plot(x, med, label="Median")
    ax.plot(x, mx, label="Max", linestyle="--")
    ax.plot(x, mn, label="Min", linestyle="--")
    ax.fill_between(x, mean - sd, mean + sd, alpha=0.2, label="Mean ± SD")
    ax.set_title(f"{p.capitalize()} fitness ({baseline})")
    ax.set_xlabel("Generation")
    ax.set_ylabel("Fitness")
    ax.legend()
    ax.grid(alpha=0.3)
save(fig, "supp_fitness.png")

fig, axes = plt.subplots(1, 2, figsize=(13, 5))
for ax, p in zip(axes, ["prey", "hunter"]):
    x, mean, _ = agg(base_df, f"mean distance {p} travelled")
    _, med, _ = agg(base_df, f"median distance {p} travelled")
    ax.plot(x, mean, label="Mean")
    ax.plot(x, med, label="Median")
    ax.set_title(f"{p.capitalize()} distance travelled ({baseline})")
    ax.set_xlabel("Generation")
    ax.set_ylabel("Distance")
    ax.legend()
    ax.grid(alpha=0.3)
save(fig, "supp_distance.png")

fig, ax = plt.subplots(figsize=(9, 5))
for col, label in [("prey survival rate", "Prey survival rate"), ("hunter survival rate", "Hunter survival rate")]:
    x, m, _ = agg(base_df, col)
    ax.plot(x, m, label=label)
ax.set_xlabel("Generation")
ax.set_ylabel("Survival rate")
ax.set_title(f"Survival rates ({baseline})")
ax.legend()
ax.grid(alpha=0.3)
save(fig, "supp_survival.png")

# fitness function chart, only runs that reached the final generation are compared
gmax = full["generation"].max()
for fn_col in (HUNTER_FN, PREY_FN):
    done = full.groupby(fn_col)["generation"].max()
    skipped = [str(n) for n in done[done < gmax].index]
    if skipped:
        print(f"skipped incomplete runs for {fn_col}: {', '.join(skipped)}")

fig, axes = plt.subplots(2, 2, figsize=(14, 10))
panels = [
    (HUNTER_FN, "mean prey eaten", "Hunters: mean prey eaten"),
    (HUNTER_FN, "hunter survival rate", "Hunters: survival rate"),
    (PREY_FN, "mean berries eaten", "Prey: mean berries eaten"),
    (PREY_FN, "prey survival rate", "Prey: survival rate"),
]
for ax, (fn_col, metric, title) in zip(axes.ravel(), panels):
    done = full.groupby(fn_col)["generation"].max()
    names = list(done[done == gmax].index)
    means, errs = [], []
    for n in names:
        sub = full[(full[fn_col] == n) & (full["generation"] > gmax - LAST_N)]
        # one value per condition and repeat, error bar is the sd across them
        vals = sub.groupby(["condition", "repeat"])[metric].mean().to_numpy()
        means.append(vals.mean())
        errs.append(vals.std(ddof=1) if len(vals) > 1 else 0)
    ax.bar(range(len(names)), means, yerr=errs, capsize=4)
    ax.set_xticks(range(len(names)))
    ax.set_xticklabels(names, rotation=60, ha="right")
    ax.set_title(f"{title}\nMean of last {LAST_N} generations, error bars show SD across repeats")
    ax.set_xlabel("Fitness function")
    ax.set_ylabel(metric)
    ax.grid(axis="y", alpha=0.3)
save(fig, "fitness_function_chart.png")

# action share per condition, prey on the left and hunters on the right
actions = ["up", "down", "left", "right"]
fig, axes = plt.subplots(len(conditions), 2, figsize=(13, 3.2 * len(conditions)), squeeze=False, sharey=True)
for i, c in enumerate(conditions):
    sub = df[df["condition"] == c]
    for j, p in enumerate(["prey", "hunter"]):
        ax = axes[i][j]
        cols = [f"{p} {a} action count" for a in actions]
        means = sub.groupby("generation")[cols].mean()
        shares = means.div(means.sum(axis=1), axis=0)
        ax.stackplot(shares.index.to_numpy(), shares.to_numpy().T, labels=[a.capitalize() for a in actions])
        ax.set_ylim(0, 1)
        ax.set_xlim(shares.index.min(), shares.index.max())
        ax.set_title(f"{p.capitalize()} action share ({c})")
        ax.set_xlabel("Generation")
        ax.set_ylabel("Share of actions")
        if i == 0 and j == 0:
            ax.legend(loc="upper right")
save(fig, "action_share.png")

plt.show()