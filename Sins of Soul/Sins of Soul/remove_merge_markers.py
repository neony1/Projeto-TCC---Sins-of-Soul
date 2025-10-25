# salvar como remove_merge_markers.py
import re

arquivo = "Assets/Scenes/Cena2Boss.unity"  # coloque o caminho do seu arquivo
with open(arquivo, "r", encoding="utf-8") as f:
    conteudo = f.read()

# remove tudo entre <<<<<<< HEAD e ======= (sua versão)
conteudo = re.sub(r"<<<<<<< HEAD[\s\S]*?=======\n", "", conteudo)
# remove marcadores finais >>>>>>> origin/Nick
conteudo = re.sub(r">>>>>>> origin/Nick\n", "", conteudo)

with open(arquivo, "w", encoding="utf-8") as f:
    f.write(conteudo)

print("Conflitos removidos do arquivo!")