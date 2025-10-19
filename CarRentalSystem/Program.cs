
using CarRentalSystem;
using System.ComponentModel.Design;

List<Person> persons = new ();
List<Vehicle> vehicles = new ();
List<Rental> rentals = new ();

string menu, typePerson, name, phone, cpf, cnpj, typeVehicle, brandModel, licensePlate, color, type, gas ;
int year, doors, passengers, axle, load, rentalDays, dayValue;


do
{
    Console.WriteLine("_____ Sistema de Locação de Veículos _____");
    Console.WriteLine("O que gostaria de acessar?" +
        "\n1 - Cadastrar Parceiro" +
        "\n2 - Cadastrar Veículo" +
        "\n3 - Registrar Locação" + 
        "\n4 - Consultar Cadastros e Locações" +
        "\n0 - Sair");
    menu = Console.ReadLine ()!;
    Console.Clear();


    switch (menu)
    {
        case "1":
            Console.WriteLine("____________ Cadastro de Parceiro ____________");
            Console.WriteLine("Qual pessoa será cadastrada?\n1 - Física\n2 - Jurídica");
            typePerson = Console.ReadLine()!;
            while (typePerson != "1" && typePerson != "2")
            {
                Console.Clear ();
                Console.WriteLine("Opção inválida");
                Console.WriteLine("Qual pessoa será cadastrada?\n1 - Física\n2 - Jurídica");
                typePerson = Console.ReadLine()!;
            }

            Console.Clear();

            Console.WriteLine("Informe o nome do parceiro: ");
            name = Console.ReadLine()!;
            Console.WriteLine("Informe o telefone: ");
            phone = Console.ReadLine()!;

            if (typePerson == "1")
            {
                Console.WriteLine("Informe CPF");
                cpf = Console.ReadLine()!;

                persons.Add(new NaturalPerson(name, phone, cpf));
            }
            else
            {
                Console.WriteLine("Informe CNPJ");
                cnpj = Console.ReadLine()!;

                persons.Add(new LegalPerson(name, phone, cnpj));
            }
            break;
        case "2":
            Console.WriteLine("____________ Cadastro de Veículo ____________");
            Console.WriteLine("Qual veículo será cadastrado?\n1 - Carro\n2 - Moto\n3 - Caminhão");
            typeVehicle = Console.ReadLine()!;
            while(typeVehicle != "1" && typeVehicle != "2" && typeVehicle != "3")
            {
                Console.WriteLine("Opção inválida");
                Console.WriteLine("Qual veículo será cadastrado?\n1 - Carro\n2 - Moto\n3 - Caminhão");
                typeVehicle = Console.ReadLine()!;
            }

            Console.WriteLine("Informe a marca - modelo do veículo:");
            brandModel = Console.ReadLine()!;
            Console.WriteLine("Informe a placa do veículo:");
            licensePlate = Console.ReadLine()!;
            Console.WriteLine("Informe o ano de fabricação:");
            year = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Informe a cor: ");
            color = Console.ReadLine()!;

            if (typeVehicle == "1") 
            {
                Console.WriteLine("Informe quantas portas tem o carro: ");
                doors = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Informe quantos passageiros suporta o carro:");
                passengers = int.Parse(Console.ReadLine()!);

                vehicles.Add(new Car(brandModel, licensePlate, year, color, doors, passengers));
            }
            else 
            {
                if(typeVehicle == "2") 
                {
                    Console.WriteLine("Informe o tipo (trail, street, scooter ou esportiva:");
                    type = Console.ReadLine()!;
                    Console.WriteLine("Informe o tipo de combustível: ");
                    gas = Console.ReadLine()!;

                    vehicles.Add(new Motorcycle(brandModel, licensePlate, year, color, type, gas));
                }
                else 
                {
                    Console.WriteLine("Informe o número de eixos:");
                    axle = int.Parse(Console.ReadLine()!);
                    Console.WriteLine("Informe a capacidade de carga total: ");
                    load = int.Parse(Console.ReadLine()!);

                    vehicles.Add(new Truck(brandModel, licensePlate, year, color, axle, load));

                }
            }
            break;
        case "3":
            Console.WriteLine("____________ Registro de Locação ____________");
            Console.WriteLine("Informe o tipo de pessoa que esta alugando um veículo:\n1 - Física\n2 - Jurídica");
            typePerson = Console.ReadLine()!;
            while (typePerson != "1" && typePerson != "2")
            {
                Console.WriteLine("Opção inválida");
                Console.WriteLine("Informe o tipo de pessoa que esta alugando um veículo:\n1 - Física\n2 - Jurídica");
                typePerson = Console.ReadLine()!;
            }

            Console.Clear();

            NaturalPerson? naturalPerson = null;
            LegalPerson? legalPerson = null;
            Vehicle? vehiclesRent = null;

            if (typePerson == "1")
            {
                do
                {
                    Console.WriteLine("Informe o CPF para busca: ");
                    cpf = (Console.ReadLine()!);

                    naturalPerson = persons
                        .OfType<NaturalPerson>()
                        .FirstOrDefault(p => p.CPF == cpf);
                    if (naturalPerson == null)
                    {
                        Console.WriteLine("CPF não encontrado");
                    }

                } while (naturalPerson == null);
            }
            else
            {
                do
                {
                    Console.WriteLine("Informe o CNPJ para busca: ");
                    cnpj = (Console.ReadLine()!);

                    legalPerson = persons
                    .OfType<LegalPerson>()
                    .FirstOrDefault(p => p.CNPJ == cnpj);
                    if (legalPerson == null)
                    {
                        Console.Clear();
                        Console.WriteLine("CNPJ não encontrado");
                    }
                } while (legalPerson == null);
            }

            do
            {
                Console.WriteLine("Informe a placa do veiculo que está sendo alugado: ");
                licensePlate = Console.ReadLine()!;
                vehiclesRent = vehicles.FirstOrDefault(v => v.LicensePlate == licensePlate);
                if(vehiclesRent == null) 
                {
                    Console.Clear();
                    Console.WriteLine("Placa não encontrada");
                }
            } while (licensePlate == null);


            Console.WriteLine("Por quantos dias o veiculo será locado?");
            rentalDays = int.Parse(Console.ReadLine()!);
            Console.WriteLine("Qual o valor da diária da locação?");
            dayValue = int.Parse(Console.ReadLine()!);

            Person personRenting = (Person)legalPerson ?? naturalPerson!;

            rentals.Add(new Rental(personRenting, vehiclesRent, rentalDays, dayValue));
            
            Console.WriteLine("Sua locação foi concluida");
            break;
        case "4":

            Console.WriteLine("Selecione qual lista gostaria de visualizar: " +
                "\n1 - Listar Parceiros" +
                "\n2 - Listar Veículos" +
                "\n3 - Listar Locações");
            menu = Console.ReadLine()!;
            while(menu != "1" && menu != "2" && menu != "3") 
            {
                Console.WriteLine("Opção inválida");
                Console.WriteLine("Selecione qual lista gostaria de visualizar: " +
                "\n1 - Listar Parceiros" +
                "\n2 - Listar Veículos" +
                "\n3 - Listar Locações");
            }

            if(menu == "1")
            {
                foreach(var person in persons) 
                {
                    Console.WriteLine("-------------------------------------------------------------");
                    Console.WriteLine(person.ToString());
                }
            }
            else
            {
                if(menu == "2")
                {
                    foreach (var vehicle in vehicles)
                    {
                        Console.WriteLine("-------------------------------------------------------------");
                        Console.WriteLine(vehicle.ToString());
                    }
                }
                else 
                {
                    foreach (var rental in rentals)
                    {
                        Console.WriteLine("-------------------------------------------------------------");
                        rental.ShowRental();
                    }
                }
            }
            break;
        case "0":
            Console.WriteLine("\n_____ Programa Encerrado _____\n");
            break;
        default:
            while (menu != "1" && menu != "2" && menu != "3" && menu != "4" && menu != "0")
            {
                Console.Clear();
                Console.WriteLine("Opção não encontrada!");
                Console.WriteLine("O que gostaria de acessar?" +
                "\n1 - Cadastrar Parceiro" +
                "\n2 - Cadastrar Veículo" +
                "\n3 - Registrar Locação" +
                "\n4 - Consultar Cadastros e Locações" +
                "\n0 - Sair");
                menu = Console.ReadLine()!;
            }
            break;
    }

} while (menu != "0");







