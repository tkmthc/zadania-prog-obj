from datetime import datetime


class Car:
    def __init__(self, car_id, brand, model, car_type, daily_price):
        self.id = car_id
        self.brand = brand
        self.model = model
        self.type = car_type          
        self.daily_price = daily_price
        self.is_available = True

    def __str__(self):
        status = "DOSTEPNY" if self.is_available else "WYNAJETY"
        return f"[{self.id}] {self.brand} {self.model} | {self.type} | {self.daily_price} zl/dzien | {status}"


class Customer:
    def __init__(self, customer_id, name):
        self.id = customer_id
        self.name = name

    def __str__(self):
        return f"[{self.id}] {self.name}"


class Rental:
    def __init__(self, rental_id, car, customer, days):
        self.id = rental_id
        self.car = car
        self.customer = customer
        self.days = days
        self.start_date = datetime.now()
        self.end_date = None
        self.total_cost = self.calculate_cost()

    def calculate_cost(self):
        multiplier = 1.0
        if self.car.type.lower() == "economy":
            multiplier = 1.0
        elif self.car.type.lower() == "suv":
            multiplier = 1.2
        elif self.car.type.lower() == "premium":
            multiplier = 1.5

        return self.days * self.car.daily_price * multiplier

    def is_active(self):
        return self.end_date is None

    def close(self):
        self.end_date = datetime.now()

    def __str__(self):
        if self.is_active():
            return f"[{self.id}] {self.car.brand} {self.car.model} -> {self.customer.name} | dni: {self.days} | koszt: {self.total_cost:.2f} zl | AKTYWNY"
        return f"[{self.id}] {self.car.brand} {self.car.model} -> {self.customer.name} | dni: {self.days} | koszt: {self.total_cost:.2f} zl | ZAKONCZONY"


def read_int(prompt):
    while True:
        s = input(prompt).strip()
        try:
            return int(s)
        except ValueError:
            print("Blad: wpisz liczbe calkowita.")


def read_positive_int(prompt):
    while True:
        x = read_int(prompt)
        if x <= 0:
            print("Blad: liczba musi byc > 0.")
        else:
            return x


def pause():
    input("Enter aby kontynuowac...")


def find_car(cars, car_id):
    for c in cars:
        if c.id == car_id:
            return c
    return None


def find_customer(customers, customer_id):
    for c in customers:
        if c.id == customer_id:
            return c
    return None


def find_rental(rentals, rental_id):
    for r in rentals:
        if r.id == rental_id:
            return r
    return None


def list_cars(cars, only_available=False):
    print("\n--- Samochody ---")
    for c in cars:
        if only_available and not c.is_available:
            continue
        print(c)


def list_customers(customers):
    print("\n--- Klienci ---")
    for c in customers:
        print(c)


def list_rentals(rentals, only_active=False):
    print("\n--- Wynajmy ---")
    for r in rentals:
        if only_active and not r.is_active():
            continue
        print(r)


def add_customer(customers, next_customer_id):
    name = input("Imie i nazwisko klienta: ").strip()
    if name == "":
        print("Blad: nazwa nie moze byc pusta.")
        return next_customer_id

    customers.append(Customer(next_customer_id, name))
    print("Dodano klienta.")
    return next_customer_id + 1


def rent_car(cars, customers, rentals, next_rental_id):
    print("\nWynajem samochodu")
    list_cars(cars, only_available=True)

    car_id = read_int("Podaj ID samochodu: ")
    car = find_car(cars, car_id)
    if car is None:
        print("Nie ma takiego samochodu.")
        return next_rental_id
    if not car.is_available:
        print("Ten samochod jest juz wynajety.")
        return next_rental_id

    list_customers(customers)
    customer_id = read_int("Podaj ID klienta: ")
    customer = find_customer(customers, customer_id)
    if customer is None:
        print("Nie ma takiego klienta.")
        return next_rental_id

    days = read_positive_int("Na ile dni? ")
    rental = Rental(next_rental_id, car, customer, days)
    rentals.append(rental)
    car.is_available = False

    print(f"Wynajem utworzony. Koszt: {rental.total_cost:.2f} zl")
    return next_rental_id + 1


def return_car(rentals):
    print("\nZwrot samochodu")
    list_rentals(rentals, only_active=True)

    rental_id = read_int("Podaj ID wynajmu do zakonczenia: ")
    rental = find_rental(rentals, rental_id)

    if rental is None:
        print("Nie ma takiego wynajmu.")
        return

    if not rental.is_active():
        print("Ten wynajem jest juz zakonczony.")
        return

    rental.close()
    rental.car.is_available = True
    print("Zwrot przyjety. Wynajem zakonczony.")


def main():
    cars = [
        Car(1, "Toyota", "Yaris", "Economy", 120),
        Car(2, "Skoda", "Octavia", "Economy", 150),
        Car(3, "Nissan", "Qashqai", "SUV", 220),
        Car(4, "BMW", "5", "Premium", 400),
    ]
    customers = [
        Customer(1, "Jan Kowalski"),
        Customer(2, "Anna Nowak"),
    ]
    rentals = []

    next_customer_id = 3
    next_rental_id = 1

    while True:
        print("\n=== WYPOZYCZALNIA SAMOCHODOW (PYTHON) ===")
        print("1 - Lista samochodow")
        print("2 - Lista dostepnych samochodow")
        print("3 - Lista klientow")
        print("4 - Dodaj klienta")
        print("5 - Wynajmij samochod (rezerwacja)")
        print("6 - Zwroc samochod")
        print("7 - Aktywne wynajmy")
        print("8 - Historia wynajmow")
        print("0 - Wyjscie")

        wybor = input("Wybor: ").strip()

        if wybor == "1":
            list_cars(cars, only_available=False)
            pause()
        elif wybor == "2":
            list_cars(cars, only_available=True)
            pause()
        elif wybor == "3":
            list_customers(customers)
            pause()
        elif wybor == "4":
            next_customer_id = add_customer(customers, next_customer_id)
            pause()
        elif wybor == "5":
            next_rental_id = rent_car(cars, customers, rentals, next_rental_id)
            pause()
        elif wybor == "6":
            return_car(rentals)
            pause()
        elif wybor == "7":
            list_rentals(rentals, only_active=True)
            pause()
        elif wybor == "8":
            list_rentals(rentals, only_active=False)
            pause()
        elif wybor == "0":
            print("Koniec.")
            break
        else:
            print("Nie ma takiej opcji.")


main()