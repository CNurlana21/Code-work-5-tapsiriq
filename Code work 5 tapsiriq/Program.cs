using Code_work_5_tapsiriq;

Garage garage = new Garage();
Car car = new Car("Porshe", "Dodge Challenger", 2023, "Petrol",2);
Motorcycle moto = new Motorcycle("Yamaha", "R1", 2018, "Petrol", 1000,10);
Truck truck = new Truck("Volvo", "FH", 2015,"Petrol",2,20);

garage.AddVehicle(car);
garage.AddVehicle(moto);
garage.AddVehicle(truck);
garage.ShowAllVehicles();

