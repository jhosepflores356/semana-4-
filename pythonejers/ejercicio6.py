nota = int(input("Ingrese nota: "))

if nota < 0 or nota > 20:
    print("Valor inválido")
elif nota < 10:
    print("Malo")
elif nota < 14:
    print("Regular")
elif nota < 15:
    print("Bueno")
else:
    print("Excelente")