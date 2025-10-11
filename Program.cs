using System;
using System.Globalization;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
namespace MyApp {
    internal class Program {
        static void Main() 
        {
           // Skapar en array (vektor) med 100 tillgängliga string-element som representerar 100 olika parkeringsplatser. 
            string[] garageVector = new string[100];
                for (int i = 0; i < garageVector.Length; i ++)
                {
                    garageVector[i] = ""; // Fyller varje parkeringsplats med en blank string. 
                }
            while(true)
            {
                    Console.Clear();
                    // Detta är ett välkomstmeddelande som jag har genererat med denna webbsida: https://patorjk.com/software/taag/#p=display&f=Big&t=Welcome+to+Prague+Parking&x=none&v=4&h=4&w=80&we=false    
                    Console.WriteLine(@"         
 __          __  _                            _______      _____                              _____           _    _             
 \ \        / / | |                          |__   __|    |  __ \                            |  __ \         | |  (_)            
  \ \  /\  / /__| | ___ ___  _ __ ___   ___     | | ___   | |__) | __ __ _  __ _ _   _  ___  | |__) |_ _ _ __| | ___ _ __   __ _ 
   \ \/  \/ / _ \ |/ __/ _ \| '_ ` _ \ / _ \    | |/ _ \  |  ___/ '__/ _` |/ _` | | | |/ _ \ |  ___/ _` | '__| |/ / | '_ \ / _` |
    \  /\  /  __/ | (_| (_) | | | | | |  __/    | | (_) | | |   | | | (_| | (_| | |_| |  __/ | |  | (_| | |  |   <| | | | | (_| |
     \/  \/ \___|_|\___\___/|_| |_| |_|\___|    |_|\___/  |_|   |_|  \__,_|\__, |\__,_|\___| |_|   \__,_|_|  |_|\_\_|_| |_|\__, |
                                                                            __/ |                                           __/ |
                                                                           |___/                                           |___/        ");
                    // Skriver ut ett till välkomstmeddelande och information om priser och antalet parkeringsplatser. 
                    Console.ForegroundColor = ConsoleColor.Blue; // Denna rad kod ser till att koden underifrån blir blå.
                    Console.WriteLine("Dobry den and welcome to David's parking lot in Prague!\n");
                    Console.WriteLine("Amount of parking spots:100");
                    Console.WriteLine("Hourly fee for cars:100czk");
                    Console.WriteLine("Hourly fee for motorcycles:75czk\n");
                    Console.ForegroundColor = ConsoleColor.Red; // Denna rad kod ser till att koden underifrån blir röd. 
                    // Skriver ut huvudmenyn som presenterar alla olika val som användaren kan välja mellan. 
                    Console.WriteLine("Prague parking lot menu:");
                    Console.WriteLine("[1] Park a vehicle");
                    Console.WriteLine("[2] Pick up a vehicle");
                    Console.WriteLine("[3] Move a vehicle");
                    Console.WriteLine("[4] Look up a vehicle using the license plate");
                    Console.WriteLine("[5] Show available parking spots");
                    Console.WriteLine("[6] Leave David's parking lot");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("Choose a menu option:");
                    //Användaren anger in siffra mellan 1-6 för att välja meny. 
                    string menyVal = Console.ReadLine();
                    // Switch ser till att rätt kodblock utförs baserat på användarens val av menyalternativ. 
                    switch (menyVal)
                    {
                        // Detta kodblock ger användaren möjligheten att lägga till ett fordon i parkeringshuset. 
                        case "1":
                    // Frågar användaren ifall han/hon vill lämna in en bil eller motorcykel i parkeringshuset. 
                    Console.Write("Please choose vehicle type (CAR/MC): ");
                    string vehicleType = Console.ReadLine().ToUpper(); // Användarens input konverteras till stora bokstäver och sparas som en string variabel. 
                    // Felhantering som ser till att användarens input är giltig. 
                    if (vehicleType != "CAR" && vehicleType != "MC" && vehicleType != "MOTORCYCLE")
                    {
                            Console.Clear();// I fall användarens input är fel uppstår detta meddelande som ber användaren att försöka igen. 
                            Console.WriteLine("Invalid input. Please press ENTER and try again.");
                            Console.ReadLine();
                            break;
                    }
                    // Här blir användaren hänvisad att ange registreringsnumret av fordonet. 
                    Console.WriteLine("The vehicle registration plate should contain 1-2 letters, 1-4 numbers, followed by 0-2 letters");
                    Console.Write("Please enter a vehicle registration plate: ");
                    string registration = Console.ReadLine();
                    // Regex (Regular expression) mönster sparat som string som används för att se till att användarens regisreringsnummer är giltigt. 
                    string regexPattern = @"^[A-Za-z]{1,2}[0-9]{1,4}[A-Za-z]{0,2}$";
                    //Säkerställer att regisreringsnumret stämmer överens med alla kraven och kontrollerar att det är giltigt. 
                    if (!string.IsNullOrWhiteSpace(registration) && registration.Length <= 10 && Regex.IsMatch(registration, regexPattern))
                    {
                            Console.Clear();
                            Console.WriteLine("This vehicle registration plate is valid. Please press ENTER to continue.");
                            Console.ReadLine();
                        }
                    else
                    {
                            Console.Clear();// Detta meddelande framstår när användaren anger ett felaktigt registreringsnummer
                            Console.WriteLine("This vehicle registration plate is not valid. Please press ENTER and try again.");
                            Console.ReadLine();
                            break;
                    }
                    //Försöker att hitta en ledig parkeringsplats i parkeringshuset. 
                    for (int i = 0; i < garageVector.Length; i++)
                    {
                        // Om det finns en ledig plats, parkera fordonet här. 
                        if (string.IsNullOrEmpty(garageVector[i]))
                        {
                            garageVector[i] = $"{vehicleType}#{registration}";
                                Console.Clear();
                                Console.WriteLine($"The vehicle has been parked in parking spot number {i + 1}.");
                                Console.WriteLine("Please press ENTER to continue.");
                                Console.ReadLine();
                                break;
                        }
                        // Om fordonet är MC och platsen redan har en MC, läggs den till då dubbelparkering för MC är tillåtet. 
                        else if (vehicleType == "MC" && garageVector[i].StartsWith("MC#"))
                        {
                            // Tillåter två MC på samma plats
                            if (garageVector[i].Split('|').Length < 2)
                            {
                                    Console.Clear();
                                    garageVector[i] += $"|{vehicleType}#{registration}";
                                Console.WriteLine($"The motorcycle has been parked together with another motorcycle in parking spot number {i + 1}.");
                                Console.WriteLine("Please press ENTER to continue.");
                                    Console.ReadLine();
                                    break;
                            }
                        }
                    }
                    break;
                             
                             case "2": // Hämtar ut ett fordon från parkeringshuset. 
                        Console.Clear(); 
                        // Fråga användaren efter reg-numret av fordonet som ska hämtas.
                        Console.WriteLine("Please submit the license plate of the vehicle that you want to pick up:");
                        string regToRetreive = Console.ReadLine();// Användaren anger reg-numret. 
                        for (int i = 0; i < garageVector.Length; i++) // // Loopar igenom parkeringshuset för att hitta reg-numret. 
                    {
                        if (!string.IsNullOrEmpty(garageVector[i]) && garageVector[i].Contains(regToRetreive))
                        {
                            if (garageVector[i].StartsWith("MC#")) // // Tittar om rutan innehåller en MC.
                            {
                                string[] vehicles = garageVector[i].Split('|'); // // Delar upp motorcyklarna om två står på samma parkeringsplats.
                                for (int j = 0; j < vehicles.Length; j++)
                                {
                                    if (vehicles[j].Contains(regToRetreive))
                                    {
                                        vehicles[j] = ""; // Tar bort den specefika motorcykeln. 
                                            Console.Clear();
                                            Console.WriteLine($"Retreiving motorcycle {regToRetreive} from parking spot number {i + 1}.");
                                            Console.WriteLine("Please Press ENTER to continue.");
                                            Console.ReadLine();
                                            // Sätter ihop strängen igen utan tomma delar
                                            garageVector[i] = string.Join("|", vehicles).Trim('|');
                                        if (string.IsNullOrEmpty(garageVector[i]))
                                        {
                                            garageVector[i] = "";
                                        }
                                        goto EndRetrieve;
                                    }
                                }
                            }
                            else // När det är en bil.
                            {
                                    Console.Clear();
                                    Console.WriteLine($"Retreiving car {garageVector[i]} from parking spot number {i + 1}.");
                                    Console.WriteLine("Please Press ENTER to continue.");
                                    garageVector[i] = "";
                                Console.ReadLine();
                                goto EndRetrieve; // Avsluta sökningen när fordonet hittats
                            }
                        }
                    }
                         // Koden underifrån utförs när inget fordon hittades.
                        Console.Clear();
                        Console.WriteLine("Couldn't find the vehicle. Please press ENTER and try again");
                        Console.ReadLine();
                    EndRetrieve:
                            break;
                            case "3": // Flytta på ett fordon från en parkeringsplats till en annan
    Console.Clear();
    // Frågar användaren efter registreringsnumret på fordonet som ska flyttas
    Console.Write("Please submit the registration number of the vehicle that you want to move: ");
    string regToMove = Console.ReadLine();
    bool foundVehicle = false;
    for (int i = 0; i < garageVector.Length; i++)
    {
        if (!string.IsNullOrEmpty(garageVector[i]) && garageVector[i].Contains(regToMove, StringComparison.OrdinalIgnoreCase))
        {
            foundVehicle = true;
            string vehicleToMove = "";
            bool isMotorcycle = garageVector[i].StartsWith("MC#");

            if (isMotorcycle)
            {
                // Dela upp parkeringsplatsen i två sektioner ifall 2 motorcyklar ska kunna få plats
                string[] vehicles = garageVector[i].Split('|');
                foreach (string mc in vehicles)
                {
                    if (mc.Contains(regToMove, StringComparison.OrdinalIgnoreCase))
                    {
                        vehicleToMove = mc;
                        break;
                    }
                }
                // Tar bort motorcykeln från den första platsen
                List<string> remainingVehicles = new List<string>();
                foreach (string v in vehicles)
                {
                    if (!v.Contains(regToMove, StringComparison.OrdinalIgnoreCase))
                    {
                        remainingVehicles.Add(v);
                    }
                }
                garageVector[i] = string.Join("|", remainingVehicles);

                // Om platsen är tom efter borttagning, sätt till tom sträng
                if (string.IsNullOrWhiteSpace(garageVector[i]))
                {
                    garageVector[i] = "";
                }
            }
            else
            {
                // Bil tar upp en hel parkeringsplats
                vehicleToMove = garageVector[i];
                garageVector[i] = "";
            }

            // Frågar efter ny parkeringsplats
            Console.Write($"Please enter the number of the parking spot where you want your vehicle to be placed at. (1–100) for {regToMove}: ");
            if (int.TryParse(Console.ReadLine(), out int newSpot) && newSpot >= 1 && newSpot <= 100)
            {
                newSpot--; // Konvertera user-input (1–100) till arrayindex (0–99)

                if (string.IsNullOrEmpty(garageVector[newSpot]))
                {
                    // Tom och ledig plats fordonet kan parkeras här
                    Console.Clear();
                    garageVector[newSpot] = vehicleToMove;
                    Console.WriteLine($"{regToMove} has been moved to parking spot number {newSpot + 1}.");
                }
                else if (garageVector[newSpot].StartsWith("MC#") && isMotorcycle)
                {
                    // Tillåter dubbelparkering för motorcyklar
                    Console.Clear();
                    garageVector[newSpot] += "|" + vehicleToMove;
                    Console.WriteLine($"{regToMove} has been moved to parking spot number {newSpot + 1} together with another motorcycle.");
                }
                else
                {
                    // Parkeringsplatsen är upptagen
                    Console.Clear();
                    Console.WriteLine("This parking spot is not available at the moment.");
                    
                    // Flyttar tillbaka fordonet till den ursprungliga platsen
                    if (isMotorcycle)
                    {
                        // För motorcykel, ställ tillbaka motorcykeln där den stod tidigare. 
                        if (string.IsNullOrEmpty(garageVector[i]))
                        {
                            garageVector[i] = vehicleToMove;
                        }
                        else
                        {
                            garageVector[i] += "|" + vehicleToMove;
                        }
                    }
                    else
                    {
                        // För bil, ställ tillbaka bilen där den stod tidigare. 
                        garageVector[i] = vehicleToMove;
                    }
                    
                    Console.WriteLine("The vehicle has been returned to its original spot. Please press ENTER and try again.");
                }
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Invalid parking spot number.");
                // Återställ fordonet till originalplatsen vid ogiltigt parkeringsnummer
                if (isMotorcycle)
                {
                    if (string.IsNullOrEmpty(garageVector[i]))
                    {
                        garageVector[i] = vehicleToMove;
                    }
                    else
                    {
                        garageVector[i] += "|" + vehicleToMove;
                    }
                }
                else
                {
                    garageVector[i] = vehicleToMove;
                }
                
                Console.WriteLine("The vehicle has been returned to its original spot. Please press ENTER and try again.");
            }
            
            Console.ReadLine();
            break;
        }
    }
    if (!foundVehicle)
    {
        Console.Clear();
        Console.WriteLine("The vehicle could not be found. Please press ENTER and try again.");
        Console.ReadLine();
    }
    break;
                    case "4": // Söker upp ett fordon som användaren letar efter. 
                                    Console.Write("Please enter the registration number of the vehicle that you want to find: "); // Ber användaren att ange reg-numret av fordonet som han vill söka upp. 
                string regSearch = Console.ReadLine(); // Användarens input sparas i en string-variabel. 
                bool found = false;// En bool variabel som blir true när sökningen matchar med ett fordon. 
                for (int i = 0; i < garageVector.Length; i++) // Går igenom hela parkeringshuset och letar efter det angivna registreringsnumret.
                {
                    // Ignorerar tomma parkeringsplatser när den söker genom parkeringshuset. 
                    if (!string.IsNullOrEmpty(garageVector[i]) && garageVector[i].Contains(regSearch, StringComparison.OrdinalIgnoreCase))
                    {
                                Console.Clear();
                                // När sökningen matchar med ett fordon framstår detta bekräftelsemeddelandet. 
                                Console.WriteLine($"Your search input matched with a vehicle parked on parking spot number {i + 1}: {garageVector[i]}.");  
                        found = true; // När ett fordon hittas blir bool-variabeln true. 
                                Console.ReadLine();
                                break;
                    }
                }
                if (!found)//När inget fordon hittas utförs detta kodblock. 
                {
                            Console.Clear();
                            Console.WriteLine("No vehicle was found. Please press ENTER and try again");
                            Console.ReadLine();
                        }
                break;
                    case "5":
                        // Visar statusen av alla parkeringsplatser i parkeringshuset. 
                        Console.Clear();
                        Console.WriteLine("Parking status:");
                        for (int i = 0; i < garageVector.Length; i++)
                    {
                        // // Skriver ut statusen av varje parkeringsplats och visar "Empty" om den är ledig. 
                        string status = string.IsNullOrEmpty(garageVector[i]) ? "Empty" : garageVector[i];
                        Console.WriteLine($"Parking spot {i + 1}: {status}");
                    }
                        Console.ReadLine();
                        break;
                        case "6": // Avslutar applikationen. 
                         return;
                default: // Detta kodblock utförs när användaren anger ett ogiltigt kodblock. 
                        Console.Clear();
                        Console.WriteLine("Invalid input, please try again");
                        Console.ReadLine();
                        break;
                }
                }
        }
    }
}