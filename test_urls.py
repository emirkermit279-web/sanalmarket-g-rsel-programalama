import urllib.request

urls = {
    "Taze Elma": "https://upload.wikimedia.org/wikipedia/commons/thumb/1/15/Red_Apple.jpg/320px-Red_Apple.jpg",
    "Çilek": "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4c/Garden_strawberry_%28Fragaria_%C3%97_ananassa%29_single2.jpg/320px-Garden_strawberry_%28Fragaria_%C3%97_ananassa%29_single2.jpg",
    "Yoğurt": "https://upload.wikimedia.org/wikipedia/commons/thumb/e/e6/Plain_yogurt.jpg/320px-Plain_yogurt.jpg",
    "Kaşar Peyniri": "https://upload.wikimedia.org/wikipedia/commons/thumb/3/36/Kashkaval_cheese.jpg/320px-Kashkaval_cheese.jpg",
    "Kraker": "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a7/Saltine-Crackers.jpg/320px-Saltine-Crackers.jpg",
    "Su (5L)": "https://upload.wikimedia.org/wikipedia/commons/thumb/4/44/Standard_5_gallon_water_bottle.jpg/320px-Standard_5_gallon_water_bottle.jpg",
    "Meyve Suyu": "https://upload.wikimedia.org/wikipedia/commons/thumb/0/05/Orangejuice.jpg/320px-Orangejuice.jpg",
    "Diş Macunu": "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f3/Toothpaste.jpg/320px-Toothpaste.jpg",
    "Deterjan": "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4b/Tide_laundry_detergent.jpg/320px-Tide_laundry_detergent.jpg"
}

for name, url in urls.items():
    try:
        req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
        res = urllib.request.urlopen(req)
        print(f"{name}: OK {res.status}")
    except Exception as e:
        print(f"{name}: FAILED {e}")
