import urllib.request
import re
import json

items = [
    ("Taze Elma", "apple fruit"),
    ("Muz", "banana fruit"),
    ("Domates", "tomato"),
    ("Salatalık", "cucumber"),
    ("Havuç", "carrot"),
    ("Karpuz", "watermelon"),
    ("Çilek", "strawberry"),
    ("Portakal", "orange fruit"),
    ("Üzüm", "grape fruit"),
    ("Süt (1L)", "milk glass"),
    ("Peynir", "cheese block"),
    ("Yumurta", "chicken egg"),
    ("Yoğurt", "yogurt bowl"),
    ("Tereyağı", "butter"),
    ("Kaşar Peyniri", "cheddar cheese"),
    ("Ayran", "kefir drink"),
    ("Çikolata", "chocolate bar"),
    ("Ekmek", "bread loaf"),
    ("Bisküvi", "biscuit cookies"),
    ("Cips", "potato chips"),
    ("Kraker", "crackers snack"),
    ("Kek", "slice of cake"),
    ("Kahve", "coffee cup"),
    ("Çay", "tea cup"),
    ("Su (5L)", "water bottle"),
    ("Meyve Suyu", "orange juice glass"),
    ("Kola", "cola drink"),
    ("Limonata", "lemonade"),
    ("Şampuan", "shampoo bottle"),
    ("Sabun", "bar of soap"),
    ("Deterjan", "laundry detergent"),
    ("Diş Macunu", "toothpaste"),
]

print("Starting scrape...")

results = {}
for name, query in items:
    try:
        url = "https://unsplash.com/s/photos/" + urllib.parse.quote(query)
        req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
        html = urllib.request.urlopen(req).read().decode('utf-8')
        match = re.search(r'https://images\.unsplash\.com/photo-[a-zA-Z0-9\-]+', html)
        if match:
            # add size params
            img_url = match.group(0) + "?w=400&q=80"
            results[name] = img_url
        else:
            results[name] = ""
    except Exception as e:
        results[name] = ""

for name, url in results.items():
    print(f'"{name}": "{url}",')
