import urllib.request
import json
import urllib.parse

items = {
    "Taze Elma": "Apple fruit",
    "Muz": "Banana",
    "Domates": "Tomato",
    "Salatalık": "Cucumber",
    "Havuç": "Carrot",
    "Karpuz": "Watermelon",
    "Çilek": "Strawberry",
    "Portakal": "Orange fruit",
    "Üzüm": "Grape",
    "Süt (1L)": "Milk glass",
    "Peynir": "Cheese",
    "Yumurta": "Chicken egg",
    "Yoğurt": "Yogurt",
    "Tereyağı": "Butter",
    "Kaşar Peyniri": "Cheddar cheese",
    "Ayran": "Ayran",
    "Çikolata": "Chocolate bar",
    "Ekmek": "Bread",
    "Bisküvi": "Biscuit",
    "Cips": "Potato chip",
    "Kraker": "Cracker food",
    "Kek": "Cake",
    "Kahve": "Coffee cup",
    "Çay": "Tea drink",
    "Su (5L)": "Bottled water",
    "Meyve Suyu": "Juice",
    "Kola": "Coca-Cola",
    "Limonata": "Lemonade",
    "Şampuan": "Shampoo",
    "Sabun": "Soap",
    "Deterjan": "Laundry detergent",
    "Diş Macunu": "Toothpaste",
    "Tuvalet Kağıdı": "Toilet paper"
}

results = {}
for tr, en in items.items():
    try:
        url = f"https://en.wikipedia.org/w/api.php?action=query&list=search&srsearch={urllib.parse.quote(en)}&utf8=&format=json&srlimit=1"
        req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
        data = json.loads(urllib.request.urlopen(req).read().decode('utf-8'))
        title = data['query']['search'][0]['title']
        
        img_url = f"https://en.wikipedia.org/w/api.php?action=query&prop=pageimages&titles={urllib.parse.quote(title)}&format=json&pithumbsize=400"
        req2 = urllib.request.Request(img_url, headers={'User-Agent': 'Mozilla/5.0'})
        data2 = json.loads(urllib.request.urlopen(req2).read().decode('utf-8'))
        pages = data2['query']['pages']
        img = ""
        for page_id in pages:
            if 'thumbnail' in pages[page_id]:
                img = pages[page_id]['thumbnail']['source']
        results[tr] = img
    except Exception as e:
        results[tr] = ""

print(json.dumps(results, ensure_ascii=False, indent=2))
