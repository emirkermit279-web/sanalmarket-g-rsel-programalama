import urllib.request
import re
import os
import json
import urllib.parse

queries = {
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

def normalize_name(name):
    name = name.lower()
    name = name.replace(" ", "_").replace("(", "").replace(")", "")
    name = name.replace("ş", "s").replace("ı", "i").replace("ğ", "g").replace("ü", "u").replace("ö", "o").replace("ç", "c")
    return re.sub(r'[^a-z0-9_]', '', name)

os.makedirs("images", exist_ok=True)

with open("Form2.cs", "r", encoding="utf-8") as f:
    content = f.read()

for name, query in queries.items():
    try:
        url = f"https://en.wikipedia.org/w/api.php?action=query&list=search&srsearch={urllib.parse.quote(query)}&utf8=&format=json&srlimit=1"
        req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
        data = json.loads(urllib.request.urlopen(req).read().decode('utf-8'))
        title = data['query']['search'][0]['title']
        
        img_url_req = f"https://en.wikipedia.org/w/api.php?action=query&prop=pageimages&titles={urllib.parse.quote(title)}&format=json&pithumbsize=400"
        req2 = urllib.request.Request(img_url_req, headers={'User-Agent': 'Mozilla/5.0'})
        data2 = json.loads(urllib.request.urlopen(req2).read().decode('utf-8'))
        pages = data2['query']['pages']
        img_url = ""
        for page_id in pages:
            if 'thumbnail' in pages[page_id]:
                img_url = pages[page_id]['thumbnail']['source']
        
        if img_url:
            filename = normalize_name(name) + ".jpg"
            filepath = os.path.join("images", filename)
            
            print(f"Downloading {name} from {img_url}")
            img_req = urllib.request.Request(img_url, headers={'User-Agent': 'Mozilla/5.0'})
            with urllib.request.urlopen(img_req) as response, open(filepath, 'wb') as out_file:
                out_file.write(response.read())
            
            pattern = r'tumUrunler\.Add\(new Urun \{ Isim = "' + re.escape(name) + r'", ResimUrl = System\.IO\.Path\.Combine\(Application\.StartupPath, @"\.\.\\\.\.\\images\\[^"]+"\)'
            new_code = f'tumUrunler.Add(new Urun {{ Isim = "{name}", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\\\\..\\\\images\\\\{filename}")'
            content = re.sub(pattern, new_code, content)
        else:
            print(f"No image found for {name}")
    except Exception as e:
        print(f"Error for {name}: {e}")

with open("Form2.cs", "w", encoding="utf-8") as f:
    f.write(content)

print("Images updated successfully using Wiki!")
