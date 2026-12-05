import csv
import itertools
import json

path = input()

with open(path, "r", encoding="utf-8") as f:
    data = csv.reader(f)
    data = [[int(j) for j in i] for i in data]

x_size = len(data[0])
y_size = len(data)

array: list[int | None] = [None] * (x_size * y_size)
objects = []

out = {
    "tiles": {
        "x": x_size,
        "y": y_size,
        "array": array
    },
    "objects": objects
}

for x, y in itertools.product(range(x_size), range(y_size)):
    i = data[y][x]
    tile = [0, 1, 2, 1, 1][i]
    array[x + y * x_size] = tile
    match i:
        case 3:
            objects.append({
                "x": x,
                "y": y,
                "type": 1
            })
        case 4:
            array.append(0)
            objects.append({
                "x": x,
                "y": y,
                "type": 0
            })

path = input()

with open(path, "w", encoding="utf-8") as f:
    json.dump(out, f)