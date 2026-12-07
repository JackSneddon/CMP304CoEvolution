import os
import warnings
import numpy as np
import pandas as pd
import matplotlib.pyplot as plt

# input file and output folder
CSV_PATH = "LoggedMetrics-0712.csv"
OUT_DIR = "figures"

# read the csv and tidy the column names
df = pd.read_csv(CSV_PATH)
df.columns = df.columns.str.strip().str.lstrip("~")
# drop the empty column made by the trailing comma
df = df.loc[:, ~df.columns.str.startswith("Unnamed")]
os.makedirs(OUT_DIR, exist_ok=True)

# settings, none means use all rows
BASELINE = "SinglePoint"
LAST_N = 5
HUNTER_FUNCTION = None
PREY_FUNCTION = None
CROSSOVER = None

# column names used in several places
PREY_FN = "prey fitness function"
HUNTER_FN = "hunter fitness function"
PREY_CX = "prey crossover method"
HUNTER_CX = "hunter crossover method"

# metrics used by the boxplots and the summary tables
METRICS = ["mean prey eaten", "mean berries eaten", "prey survival rate", "hunter survival rate"]
# rolling window in generations for the threshold chart
ROLL = 5

# remove spaces from the text columns
for c in (PREY_FN, HUNTER_FN, PREY_CX, HUNTER_CX):
    df[c] = df[c].astype(str).str.strip()

# one label per crossover pair, a single name when prey and hunter share the method
df["condition"] = np.where(df[PREY_CX] == df[HUNTER_CX], df[PREY_CX], df[PREY_CX] + " / " + df[HUNTER_CX])

# repeats are rows that share condition, functions and generation
if "repeat" not in df.columns:
    df["repeat"] = df.groupby(["condition", PREY_FN, HUNTER_FN, "generation"]).cumcount()

# full keeps every fitness function, only the crossover filter applies to it
full = df.copy()
if CROSSOVER is not None:
    full = full[full["condition"] == CROSSOVER]
# the two function filters apply to df, which feeds the crossover charts
if HUNTER_FUNCTION is not None:
    df = df[df[HUNTER_FN] == HUNTER_FUNCTION]
if PREY_FUNCTION is not None:
    df = df[df[PREY_FN] == PREY_FUNCTION]

# conditions in the data and the baseline used by the supplementary charts
conditions = list(df["condition"].unique())
baseline = BASELINE if BASELINE in conditions else conditions[0]
base_df = df[df["condition"] == baseline]

# what the bands and boxes are spread across, depends on which functions are pinned
if HUNTER_FUNCTION is not None and PREY_FUNCTION is not None:
    SPAN = "repeats"
elif HUNTER_FUNCTION is not None or PREY_FUNCTION is not None:
    SPAN = "the unpinned fitness function and repeats"
else:
    SPAN = "fitness pairings and repeats"
# text naming what the fitness function boxes are pooled over
POOL = "all crossover methods" if CROSSOVER is None else f"crossover method {CROSSOVER}"


def agg(data, col):
    # mean and sd per generation, sd is 0 when there is one run
    s = data.groupby("generation")[col].agg(["mean", "std"]).fillna(0)
    # x is the generations, m is the mean, last value is the sd
    return s.index.to_numpy(), s["mean"].to_numpy(), s["std"].to_numpy()


def agg_iqr(data, col):
    # median and quartiles per generation, q is the table of quantiles
    q = data.groupby("generation")[col].quantile([0.25, 0.5, 0.75]).unstack()
    # x is the generations, md is the median, q25 and q75 are the quartiles
    return q.index.to_numpy(), q[0.5].to_numpy(), q[0.25].to_numpy(), q[0.75].to_numpy()


def run_table(data, cols):
    # one row per run, holding the mean over the last n generations of that run
    keys = ["condition", PREY_FN, HUNTER_FN, "repeat"]
    # last is the final generation of each run, win keeps the rows inside the window
    last = data.groupby(keys)["generation"].transform("max")
    win = data[data["generation"] > last - LAST_N]
    return win.groupby(keys)[cols].mean().reset_index()


def summarise(rt_, key):
    # mean, median, sd and quartiles of the run values for each metric, grouped by key
    g = rt_.groupby(key)[METRICS]
    out = pd.concat({
        "mean": g.mean(),
        "median": g.median(),
        "sd": g.std(),
        "q25": g.quantile(0.25),
        "q75": g.quantile(0.75),
    }, axis=1)
    out.columns = [f"{col} {stat}" for stat, col in out.columns]
    return out


def rho_table(xc, yc):
    # spearman rho across runs at each generation, then the mean over generations per condition
    out = {}
    for c in conditions:
        sub = df[df["condition"] == c]
        # constant columns give nan, which the mean skips, so the warning is silenced
        with warnings.catch_warnings():
            warnings.simplefilter("ignore")
            per_gen = sub.groupby("generation")[[xc, yc]].apply(lambda g: g[xc].corr(g[yc], method="spearman"))
        out[c] = per_gen.mean()
    return out


def fmt(v):
    # two decimal places, or the word missing when the value is nan
    return f"{v:.2f}" if pd.notna(v) else "n/a"


def save(fig, name):
    # tidy the layout then write the png to the output folder
    fig.tight_layout()
    fig.savefig(os.path.join(OUT_DIR, name), dpi=150)


def line_band(ax, col, title, ylabel):
    # one line per condition with a band of one sd either side of the mean
    for c in conditions:
        # x is generation, m is mean, s is sd
        x, m, s = agg(df[df["condition"] == c], col)
        ax.plot(x, m, label=c)
        ax.fill_between(x, m - s, m + s, alpha=0.2)
    ax.set_title(title)
    ax.set_xlabel("Generation")
    ax.set_ylabel(ylabel)
    ax.legend()
    ax.grid(alpha=0.3)


def line_iqr(ax, col, title, ylabel):
    # one median line per condition with a band between the quartiles
    for c in conditions:
        # x is generation, md is median, q25 and q75 bound the band
        x, md, q25, q75 = agg_iqr(df[df["condition"] == c], col)
        ax.plot(x, md, label=c)
        ax.fill_between(x, q25, q75, alpha=0.2)
    ax.set_title(title)
    ax.set_xlabel("Generation")
    ax.set_ylabel(ylabel)
    ax.legend()
    ax.grid(alpha=0.3)


# learning curves, hunters on the left and prey on the right, band is 1 sd
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
line_band(axes[0], "mean prey eaten", f"Hunters: mean prey eaten\nband is 1 sd across {SPAN}", "Mean prey eaten per hunter")
line_band(axes[1], "mean berries eaten", f"Prey: mean berries eaten\nband is 1 sd across {SPAN}", "Mean berries eaten per prey")
save(fig, "learning_curves.png")

# median learning curves with the interquartile range as the band
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
line_iqr(axes[0], "mean prey eaten", f"Hunters: median mean prey eaten\nband is the interquartile range across {SPAN}", "Mean prey eaten per hunter")
line_iqr(axes[1], "mean berries eaten", f"Prey: median mean berries eaten\nband is the interquartile range across {SPAN}", "Mean berries eaten per prey")
save(fig, "learning_curves_median_iqr.png")

# one coevolution chart per condition, hunter mean prey eaten on the left axis and prey survival rate on the right
for c in conditions:
    sub = df[df["condition"] == c]
    fig, ax1 = plt.subplots(figsize=(9, 5))
    # hm is hunter mean prey eaten, ps is prey survival rate, both per generation
    x, hm, _ = agg(sub, "mean prey eaten")
    _, ps, _ = agg(sub, "prey survival rate")
    # l1 and l2 are the line handles for the combined legend
    l1 = ax1.plot(x, hm, color="tab:red", label="Hunter mean prey eaten")
    ax1.set_xlabel("Generation")
    ax1.set_ylabel("Hunter mean prey eaten", color="tab:red")
    # ax2 shares the x axis with ax1 and holds the right hand axis
    ax2 = ax1.twinx()
    l2 = ax2.plot(x, ps, color="tab:blue", label="Prey survival rate")
    ax2.set_ylabel("Prey survival rate", color="tab:blue")
    ax1.legend(l1 + l2, [l.get_label() for l in l1 + l2], loc="best")
    ax1.set_title(f"Coevolution ({c})")
    ax1.grid(alpha=0.3)
    # safe is the condition name with symbols swapped for underscores, used in the file name
    safe = "".join(ch if ch.isalnum() else "_" for ch in c)
    save(fig, f"coevolution_{safe}.png")

# one row per run, so each box is one point per run over the last n generations
rt_df = run_table(df, METRICS)
# runs may not be independent if they share a seed, so the boxes may understate the spread
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
for ax, (col, title) in zip(axes, [("mean prey eaten", "Hunters: mean prey eaten"), ("mean berries eaten", "Prey: mean berries eaten")]):
    # data holds one list per condition, each value is one run
    data = [rt_df.loc[rt_df["condition"] == c, col].to_numpy() for c in conditions]
    ax.boxplot(data)
    ax.set_xticks(range(1, len(conditions) + 1))
    ax.set_xticklabels(conditions)
    ax.set_title(f"{title}\nbox: one point per run over the last {LAST_N} generations\nspread across {SPAN}")
    ax.set_xlabel("Crossover method")
    ax.set_ylabel(col)
    ax.tick_params(axis="x", rotation=45)
    ax.grid(axis="y", alpha=0.3)
save(fig, "crossover_boxplot.png")

# diversity over generations, prey on the left and hunters on the right, band is 1 sd
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
line_band(axes[0], "prey population diversity", f"Prey population diversity\nband is 1 sd across {SPAN}", "Diversity")
line_band(axes[1], "hunter population diversity", f"Hunter population diversity\nband is 1 sd across {SPAN}", "Diversity")
save(fig, "diversity_over_generations.png")

# rho per condition for each diversity and performance pair, averaged over generations
rho_prey = rho_table("prey population diversity", "mean berries eaten")
rho_hunter = rho_table("hunter population diversity", "mean prey eaten")
# pairs holds the diversity column, performance column, panel label and rho values for each panel
pairs = [
    ("prey population diversity", "mean berries eaten", "Prey", rho_prey),
    ("hunter population diversity", "mean prey eaten", "Hunters", rho_hunter),
]
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
# xc is the diversity column, yc is the performance column
for ax, (xc, yc, label, rho) in zip(axes, pairs):
    # one condition colours points by generation, several conditions colour by condition
    if len(conditions) == 1:
        sc = ax.scatter(df[xc], df[yc], c=df["generation"], cmap="viridis", s=18)
        fig.colorbar(sc, ax=ax, label="Generation")
        extra = f", rho {fmt(rho[conditions[0]])}"
    else:
        for c in conditions:
            sub = df[df["condition"] == c]
            ax.scatter(sub[xc], sub[yc], s=18, alpha=0.7, label=f"{c}, rho {fmt(rho[c])}")
        ax.legend()
        extra = ""
    ax.set_xlabel(xc)
    ax.set_ylabel(yc)
    ax.set_title(f"{label}: diversity vs performance{extra}\nrho is spearman across runs per generation, averaged over generations")
    ax.grid(alpha=0.3)
save(fig, "diversity_vs_performance.png")

# metrics holds the two performance columns for the threshold bar chart
metrics = [
    ("mean prey eaten", "Hunters: mean prey eaten"),
    ("mean berries eaten", "Prey: mean berries eaten"),
]
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
for ax, (col, title) in zip(axes, metrics):
    # series maps each condition to its generations and rolling mean values
    series = {}
    for c in conditions:
        x, m, _ = agg(df[df["condition"] == c], col)
        # rolling mean over roll generations, min periods of 1 keeps the early points
        series[c] = (x, pd.Series(m).rolling(ROLL, min_periods=1).mean().to_numpy())
    # threshold is 90 percent of the range shared by all conditions, lo and hi are its bounds
    lo = min(m.min() for _, m in series.values())
    hi = max(m.max() for _, m in series.values())
    thr = lo + 0.9 * (hi - lo)
    # gens holds the first generation at or above thr for each condition, none when it is never reached
    gens = []
    for x, m in series.values():
        hit = np.flatnonzero(m >= thr)
        gens.append(x[hit[0]] if hit.size else None)
    reached = [g for g in gens if g is not None]
    top = max(reached) if reached else 1
    # bars for conditions that reach thr, text in place of a bar for the rest
    for i, g in enumerate(gens):
        if g is None:
            ax.text(i, 0, "N/A", ha="center", va="bottom")
        else:
            ax.bar(i, g)
    ax.set_xticks(range(len(conditions)))
    ax.set_xticklabels([str(c) for c in series], rotation=45, ha="right")
    ax.set_ylim(0, max(top, 1) * 1.15)
    ax.set_title(f"{title}\nGenerations to reach {thr:.3g} (90% of observed range), {ROLL} gen rolling mean\nN/A means never reached")
    ax.set_ylabel("Generation")
    ax.grid(axis="y", alpha=0.3)
save(fig, "generations_to_threshold.png")

# supplementary fitness charts for the baseline condition, one panel per role
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
for ax, p in zip(axes, ["prey", "hunter"]):
    # p is the role, the rest are the logged fitness statistics for it
    x, mean, _ = agg(base_df, f"mean {p} fitness")
    _, med, _ = agg(base_df, f"median {p} fitness")
    _, mx, _ = agg(base_df, f"max {p} fitness")
    _, mn, _ = agg(base_df, f"min {p} fitness")
    _, sd, _ = agg(base_df, f"{p} fitness standard deviation")
    ax.plot(x, mean, label="Mean")
    ax.plot(x, med, label="Median")
    ax.plot(x, mx, label="Max", linestyle="--")
    ax.plot(x, mn, label="Min", linestyle="--")
    # band is the mean plus or minus the average logged sd
    ax.fill_between(x, mean - sd, mean + sd, alpha=0.2, label="Mean ± SD")
    ax.set_title(f"{p.capitalize()} fitness ({baseline})\nband is mean fitness plus or minus average logged fitness sd")
    ax.set_xlabel("Generation")
    ax.set_ylabel("Fitness")
    ax.legend()
    ax.grid(alpha=0.3)
save(fig, "supp_fitness.png")

# supplementary distance charts for the baseline condition, one panel per role
fig, axes = plt.subplots(1, 2, figsize=(13, 5))
for ax, p in zip(axes, ["prey", "hunter"]):
    # mean and med are the mean and median distance travelled per generation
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

# supplementary survival chart, both roles on one set of axes
fig, ax = plt.subplots(figsize=(9, 5))
# col is the survival column and label is its legend text
for col, label in [("prey survival rate", "Prey survival rate"), ("hunter survival rate", "Hunter survival rate")]:
    x, m, _ = agg(base_df, col)
    ax.plot(x, m, label=label)
ax.set_xlabel("Generation")
ax.set_ylabel("Survival rate")
ax.set_title(f"Survival rates ({baseline})")
ax.legend()
ax.grid(alpha=0.3)
save(fig, "supp_survival.png")

# one row per run across all functions, used by the fitness function boxes and tables
rt_full = run_table(full, METRICS)
# fitness function boxplots, four panels with one box per function
fig, axes = plt.subplots(2, 2, figsize=(14, 10))
# panels holds the function column, the metric, the title and the other role for each panel
panels = [
    (HUNTER_FN, "mean prey eaten", "Hunters: mean prey eaten", "prey"),
    (HUNTER_FN, "hunter survival rate", "Hunters: survival rate", "prey"),
    (PREY_FN, "mean berries eaten", "Prey: mean berries eaten", "hunter"),
    (PREY_FN, "prey survival rate", "Prey: survival rate", "hunter"),
]
for ax, (fn_col, metric, title, opp) in zip(axes.ravel(), panels):
    # names lists the functions in this column, data holds the run values for each function
    names = list(rt_full[fn_col].unique())
    data = [rt_full.loc[rt_full[fn_col] == n, metric].to_numpy() for n in names]
    ax.boxplot(data)
    ax.set_xticks(range(1, len(names) + 1))
    ax.set_xticklabels(names, rotation=60, ha="right")
    ax.set_title(f"{title}\nbox: one point per run over the last {LAST_N} generations\npooled over {opp} functions and {POOL}")
    ax.set_xlabel("Fitness function")
    ax.set_ylabel(metric)
    ax.grid(axis="y", alpha=0.3)
save(fig, "fitness_function_boxplot.png")

# summary tables over the last generations, one row per crossover method and per fitness function
crossover_summary = summarise(rt_df, "condition")
crossover_summary["spearman rho prey diversity"] = pd.Series(rho_prey)
crossover_summary["spearman rho hunter diversity"] = pd.Series(rho_hunter)
crossover_summary.to_csv(os.path.join(OUT_DIR, "summary_crossover.csv"))
summarise(rt_full, HUNTER_FN).to_csv(os.path.join(OUT_DIR, "summary_hunter_function.csv"))
summarise(rt_full, PREY_FN).to_csv(os.path.join(OUT_DIR, "summary_prey_function.csv"))

# action share per condition, prey on the left and hunters on the right
actions = ["up", "down", "left", "right"]
fig, axes = plt.subplots(len(conditions), 2, figsize=(13, 3.2 * len(conditions)), squeeze=False, sharey=True)
# i is the row for a condition, c is its name
for i, c in enumerate(conditions):
    sub = df[df["condition"] == c]
    # j is the column, p is the role
    for j, p in enumerate(["prey", "hunter"]):
        ax = axes[i][j]
        # cols lists the four action count columns for this role
        cols = [f"{p} {a} action count" for a in actions]
        # means is the mean count per generation, shares turns the counts into fractions that sum to 1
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