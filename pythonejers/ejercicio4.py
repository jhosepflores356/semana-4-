categoria = input("Categoria (A/B): ")
anios = int(input("Años de servicio: "))
sueldo = 1000

if categoria == "A":
    if anios >= 5:
        sueldo += 500
    else:
        sueldo += 200
else:
    if anios >= 5:
        sueldo += 300
    else:
        sueldo += 100

print("Sueldo final:", sueldo)