edad = int(input("Edad: "))

if edad >= 18:
    print("Acceso permitido")
else:
    faltan = abs(18 - edad)
    print("Acceso denegado, te faltan", faltan, "años")