def zadanie1_kalkulator():
    print("Zadanie 1: Prosty kalkulator dwóch liczb")

    a = float(input("Podaj pierwsza liczbe: "))
    b = float(input("Podaj druga liczbe: "))
    op = input("Wybierz operacje (+, -, *, /): ")

    if op == "+":
        wynik = a + b
        print("Wynik:", wynik)
    elif op == "-":
        wynik = a - b
        print("Wynik:", wynik)
    elif op == "*":
        wynik = a * b
        print("Wynik:", wynik)
    elif op == "/":
        if b == 0:
            print("Nie mozna dzielic przez zero!")
        else:
            wynik = a / b
            print("Wynik:", wynik)
    else:
        print("Nieznana operacja!")


def zadanie2_temperatura():
    print("Zadanie 2: Konwerter temperatur (Celsjusz ↔ Fahrenheit)")

    kierunek = input("Wpisz C (C->F) lub F (F->C): ")

    if kierunek == "C" or kierunek == "c":
        c = float(input("Podaj temperature w C: "))
        f = c * 1.8 + 32
        print(f"{c}°C = {f}°F")
    elif kierunek == "F" or kierunek == "f":
        f = float(input("Podaj temperature w F: "))
        c = (f - 32) / 1.8
        print(f"{f}°F = {c}°C")
    else:
        print("Zly wybor! Wpisz C lub F.")


def zadanie3_srednia_ocen():
    print("Zadanie 3: Srednia ocen ucznia")

    n = int(input("Ile ocen chcesz podac? "))

    suma = 0.0
    for i in range(n):
        ocena = float(input(f"Podaj ocene nr {i+1}: "))
        suma = suma + ocena

    if n == 0:
        print("Nie da sie policzyc sredniej z 0 ocen.")
        return

    srednia = suma / n
    print(f"Srednia: {srednia:.2f}")

    if srednia >= 3.0:
        print("Uczen zdal.")
    else:
        print("Uczen nie zdal.")


def menu():
    while True:
        print("\n=== MENU (PYTHON) ===")
        print("1 - Kalkulator")
        print("2 - Konwerter temperatur")
        print("3 - Srednia ocen")
        print("0 - Wyjscie")

        wybor = input("Wybierz opcje: ")

        if wybor == "1":
            zadanie1_kalkulator()
        elif wybor == "2":
            zadanie2_temperatura()
        elif wybor == "3":
            zadanie3_srednia_ocen()
        elif wybor == "0":
            print("Koniec programu.")
            break
        else:
            print("Nie ma takiej opcji.")


menu()