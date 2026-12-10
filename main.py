import csv
import matplotlib.pyplot as plt


if __name__ == '__main__':
    values = {"A": [], "B": []}
    with open("bin/results.csv", "r") as f:
        data = csv.DictReader(f)
        for row in data:
            values["A"].append(float(row["A"]))
            values["B"].append(float(row["B"]))

    fig, ax = plt.subplots(figsize=(1600/plt.rcParams['figure.dpi'], 1200/plt.rcParams['figure.dpi']), layout="constrained")
    res = ax.grouped_bar(values, orientation="horizontal", tick_labels=[str(i) for i in range(40)], group_spacing=1)
    for container in res.bar_containers:
        ax.bar_label(container, padding=3)

    ax.set_ylabel("Landings")
    ax.set_title("Monopoly Landing Distribution Difference Between Strategies")
    ax.legend(loc="upper left", ncols=len(values))
    # ax.set_ylim(0, 40)
    plt.show()