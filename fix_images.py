import re
import os
import urllib.request

form2_path = "Form2.cs"
with open(form2_path, "r", encoding="utf-8") as f:
    content = f.read()

# Pattern to find tumUrunler.Add lines
# e.g.: tumUrunler.Add(new Urun { Isim = "Muz", ResimUrl = "https://images.unsplash.com/photo-...", Fiyat = 45.00m, Kategori = "Meyve & Sebze" });
pattern = r'tumUrunler\.Add\(new Urun \{ Isim = "(.*?)", ResimUrl = "(https://images\.unsplash\.com/.*?)", Fiyat = (.*?) \}\);'

def normalize_name(name):
    name = name.lower()
    name = name.replace(" ", "_")
    name = name.replace("ş", "s").replace("ı", "i").replace("ğ", "g").replace("ü", "u").replace("ö", "o").replace("ç", "c")
    name = re.sub(r'[^a-z0-9_]', '', name)
    return name

os.makedirs("images", exist_ok=True)

matches = re.finditer(pattern, content)
for match in matches:
    isim = match.group(1)
    url = match.group(2)
    filename = normalize_name(isim) + ".jpg"
    filepath = os.path.join("images", filename)
    
    print(f"Downloading {isim} from {url} to {filepath}")
    
    req = urllib.request.Request(url, headers={'User-Agent': 'Mozilla/5.0'})
    try:
        with urllib.request.urlopen(req) as response, open(filepath, 'wb') as out_file:
            data = response.read()
            out_file.write(data)
    except Exception as e:
        print(f"Failed to download {isim}: {e}")
        continue
        
    # Replace in content
    new_resim_url = f'System.IO.Path.Combine(Application.StartupPath, @"..\\..\\images\\{filename}")'
    
    # We only want to replace the specific ResimUrl in this line.
    old_line = match.group(0)
    new_line = old_line.replace(f'"{url}"', new_resim_url)
    
    content = content.replace(old_line, new_line)

with open(form2_path, "w", encoding="utf-8") as f:
    f.write(content)

print("Done replacing.")
