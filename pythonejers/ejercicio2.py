opcion = int(input("1. Saludar\n2. Despedir\nElige: "))

match opcion:
    case 1:
        print("Hola!")
    case 2:
        print("Adiós!")
    case _:
        print("Opción inválida")