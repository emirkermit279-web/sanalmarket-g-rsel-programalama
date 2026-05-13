import urllib.request
import json
import re

queries = {
    "Taze Elma": "red apple fruit",
    "Çilek": "strawberry",
    "Yoğurt": "yogurt bowl",
    "Kaşar Peyniri": "cheddar cheese block",
    "Kraker": "crackers snack",
    "Su (5L)": "plastic water bottle",
    "Meyve Suyu": "orange juice glass",
    "Diş Macunu": "toothpaste tube",
    "Deterjan": "laundry detergent bottle"
}

results = {}

for name, query in queries.items():
    try:
        url = "https://unsplash.com/s/photos/" + query.replace(" ", "-")
        req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
        html = urllib.request.urlopen(req).read().decode('utf-8')
        
        # Unsplash puts image URLs in the HTML
        match = re.search(r'(https://images\.unsplash\.com/photo-[a-zA-Z0-9\-]+)\?crop=', html)
        if match:
            results[name] = match.group(1) + "?w=400&q=80"
        else:
            results[name] = "NOT_FOUND"
    except Exception as e:
        results[name] = str(e)

print(json.dumps(results, indent=2))
