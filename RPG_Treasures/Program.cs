using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection.Metadata;
using NAudio.CoreAudioApi.Interfaces;
using NAudio.Wave;
using System.IO;
using System.Diagnostics;
using System.Xml.Serialization;

/* 
Treasure RPG Console App
The Lost Treasure of Aclazotz
Version 1.1.3
Base Story Created by Yousef and coded and imagined by Ryan Spencer
IOT1001 - Programming & Logic
*/

namespace RPG_Treasures
{
    class Program
    {
        // Game variables
        static string charName = "";
        static int playerHealth = 100;
        static bool hasKey = false;
        static bool hasTorch = false;
        static bool treasureFound = false;
        static bool hasSword = false;
        static bool hasPotion = false;
        static bool stickBroken = false;
        static bool villageFound = false;
        static bool combat = false;
        static bool victory = false;
        static string [] inventory = new string[3];
        static int itemCount = 0;
        static int gameState = 0; // 2 = Scene1, 3 = Scene2, 4 = Scene3, 5 = scene4 etc.
        static int selectInput = 0;
        static int shoreCount = 0;
        static int jungleCount = 0;
        static int deepJungleCount = 0;
        static int shipwreckCount = 0;
        static int villageCount = 0;
        static string inspectSound = "";
        static string _title = "**********************************************************************\n\t            The Lost Treasure of Aclazotz\n**********************************************************************";
        static int _contentStartLine = 4;
        static int panther = 50;
        static int option = 0;
        static bool fromMenu = false;
        
        
        // Music player variables
        static WaveOutEvent waveOut;
        static AudioFileReader audioFile;
        static string musicPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Music");
        static string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");
        static bool musicEnabled = true;
        static bool shouldLoop = false;
        static string currentMusicFile;

        // Music player methods
        static void StartBackgroundMusic(string fileName = "menu.mp3")
        {
            try
            {
                if (!musicEnabled) return;
                string filePath = Path.Combine(musicPath, fileName);
                
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Music file not found: {fileName}");
                    Console.WriteLine($"Please place your MP3 files in the Music folder: {musicPath}");
                    return;
                }
                
                // Stop any existing music
                StopBackgroundMusic();
                
                // Store the file path for looping
                currentMusicFile = filePath;
                
                // Initialize audio components
                audioFile = new AudioFileReader(filePath);
                waveOut = new WaveOutEvent();
                shouldLoop = true;
                
                // Loop the music
                waveOut.PlaybackStopped += (sender, e) =>
                {
                    if (shouldLoop && musicEnabled && currentMusicFile != null)
                    {
                        try
                        {
                            // Dispose old audio file and create a new one
                            if (audioFile != null)
                            {
                                audioFile.Dispose();
                            }
                            audioFile = new AudioFileReader(currentMusicFile);
                            if (waveOut != null)
                            {
                                waveOut.Init(audioFile);
                                waveOut.Play();
                            }
                        }
                        catch
                        {
                            // Ignore errors during looping
                            shouldLoop = false;
                        }
                    }
                };
                
                waveOut.Init(audioFile);
                waveOut.Play();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error playing music: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                StopBackgroundMusic();
            }
        }
        static void StopBackgroundMusic()
        {
            try
            {
                shouldLoop = false; // Stop looping before stopping playback
                currentMusicFile = null; // Clear the current file
                if (waveOut != null)
                {
                    waveOut.Stop();
                    waveOut.Dispose();
                    waveOut = null;
                }
                if (audioFile != null)
                {
                    audioFile.Dispose();
                    audioFile = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error stopping music: {ex.Message}");
            }
        }
    
        static void ToggleMusic()
        {
            musicEnabled = !musicEnabled;
            if (musicEnabled)
            {
                StartBackgroundMusic();
                Console.WriteLine("Music enabled");
            }
            else
            {
                StopBackgroundMusic();
                Console.WriteLine("Music disabled");
            }
        }
        
        static void PlayMenuMusic()
        {
            StartBackgroundMusic("menu.mp3");     
        }
        
        static void PlayGameMusic()
        {
            StartBackgroundMusic("game.mp3");
        }
        
        static void PlayVictoryMusic()
        {
            StartBackgroundMusic("victory.mp3");
        }
        static void PlayBattleMusic()
        {
            StartBackgroundMusic("battle.wav");
        }
        static void PlayGameOverMusic()
        {
            StartBackgroundMusic("gameover.mp3");
        }   
        static void RemoveTorchFromInventory()
        {
            for (int i = 0; i < itemCount; i++)
            {
                if (inventory[i] != null && inventory[i].Contains("Torch"))
                {
                    // Shift items down to remove the torch.
                    for (int j = i; j < itemCount - 1; j++)
                    {
                        inventory[j] = inventory[j + 1];
                    }
                    inventory[itemCount - 1] = null!; // Clear the last item.
                    itemCount--;
                    hasTorch = false;
                    break;
                }
            }
        }
        // Main menu of game. 
        static int MainMenu()
        {
            PlayMenuMusic();
            do
            {
                ClearAndKeepTitle();
                Console.WriteLine("\n\n\t\t\t    ==MAIN MENU==\n");
                Console.WriteLine("\t\t\t    1. NEW GAME");
                if (!fromMenu)
                {
                    Console.WriteLine("\t\t\t    2. LOAD GAME");
                }
                else
                {
                    Console.WriteLine("\t\t\t    2. CONTINUE GAME");
                }
                Console.WriteLine("\t\t\t    3. SAVE");
                Console.WriteLine("\t\t\t    4. TOGGLE MUSIC");
                Console.WriteLine("\t\t\t    5. EXIT");
                Console.WriteLine($"\n\t\t\t     Music: {(musicEnabled ? "ON" : "OFF")}");
                Console.Write("\n\t\t\tSelect Menu number: ");
                selectInput = Convert.ToInt32(Console.ReadLine());
                switch (selectInput)
                {
                    case 1:
                        gameState = 0;
                        break;
                    case 2:
                        if (!fromMenu)
                        {
                            gameState = 1;
                        }
                        else
                        {
                            Console.WriteLine("\nContinuing Game");
                            Loading();
                            PlayGameMusic();
                        }
                        break;
                    case 3:
                        SaveFile();
                        break;
                    case 4:
                        ToggleMusic();
                        break;
                    case 5:
                        ExitGame();
                        break;
                    default:
                        Console.WriteLine("Invalid input, try again!");
                        break;
                }
            } while (selectInput > 2 && selectInput < 5);    
            return selectInput;
        }
        static void SceneChanges() // Handles scene changes based on gameState variable.
        {
            switch (gameState)
            {
                case 0:
                    NewGame(); // Start new game.
                    break;
                case 1:
                    ContinueGame(); // Continue game from save.
                    break;
                case 2:
                    Scene1(); // Play scene 1: washed up on shore.
                    break;
                case 3:
                    Scene2(); // Play scene 2: jungle exploration.
                    break;
                case 4:
                    Scene3(); // Play scene 3: shipwreck exploration.
                    break;
                case 5:
                    Scene4(); // Play scene 4: deep cave.
                    break;
                case 6:
                    Scene5(); // Play scene 5: Jungle Combat entry.
                    break;
                case 7:
                    Scene6(); // Play scene 6: Abandoned Village.
                    break;
                case 8:
                    gameState = 8; // Exit game.
                    break;
                case 9:
                    selectInput = MainMenu(); // Return to main menu.
                    break;
                case 10:
                    GameOver(); // Game over scene.
                    break;
                case 11:
                    Victory(); // Victory scene.
                    break;
                default:
                    Console.WriteLine("ERROR: game state not found."); // Error handling for invalid game state.
                    break;
            }
        }
        // Loading dot animation for slight program delay.
        static void Loading()
        {
            for (int i = 0; i < 5; i++) // For loop for dot animation adding to whatever message is displayed before hand. 
            {
                Console.Write(".");
                Thread.Sleep(500);        
            }
        }
        static void KeyToContinue()
        {
            do
            {
                Console.Write("Select the following options:");
                Console.WriteLine("\n1. Continue");
                Console.WriteLine("2. Return to Menu");
                Console.WriteLine("3. Toggle Music On/Off");
                if (hasPotion)
                {
                    Console.WriteLine("4. Drink Health Potion");
                }
                Console.Write("Select number option: ");
                option = Convert.ToInt32(Console.ReadLine());
                switch (option)
                {
                    case 1:
                        Console.WriteLine("\nContinue..."); // Continue the game.
                        break;                        
                    case 2:
                        fromMenu = true;
                        Console.WriteLine("\nReturning to Menu"); // Return to main menu.
                        Loading();
                        MainMenu();
                        fromMenu = false;
                        break;
                    case 3:
                        ToggleMusic(); // Toggle background music on or off.
                        break;
                    case 4:
                        if (!hasPotion) // Check if player has potion.
                        {
                            Console.WriteLine("You do not have a health potion to drink!"); // Inform player they have no potion and return to gameplay.
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("You drink the health potion and restore some health!");
                            int potionHealAmount = new Random().Next(25, 51); // Random heal between 25 and 50
                            playerHealth += potionHealAmount; // Adjust the amount of health restored as needed
                            int tempHealth = potionHealAmount;
                            if (playerHealth > 100)
                            {
                                playerHealth = 100; // Cap health at 100
                            }
                            hasPotion = false;
                            RefreshStats();
                            // Remove potion from inventory
                            for (int i = 0; i < itemCount; i++)
                            {
                                if (inventory[i] == "Health Potion")
                                {
                                    // Shift items down to remove the potion
                                    for (int j = i; j < itemCount - 1; j++)
                                    {
                                        inventory[j] = inventory[j + 1];
                                    }
                                    inventory[itemCount - 1] = null!; // Clear the last item.
                                    itemCount--;
                                    
                                    break;
                                }
                            }
                            Console.WriteLine($"\n{charName} restored {tempHealth} health points!"); // Inform player of health restored.
                            Console.WriteLine($"\n**Your health is now {playerHealth} points.**"); // Display current health.
                            RefreshStats();
                            Console.Write("Press ENTER to continue");
                            ConsoleKeyInfo enter;
                            do
                            {
                                enter = Console.ReadKey(true);
                            } while (enter.Key != ConsoleKey.Enter);
                            Loading();
                            InGameHeader();
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid input, try again!"); // Handle invalid input.
                        break;
                }
                break;
            } while (true);          
        }
        // New game play starting point. 
        static void NewGame()
        {
            // Reset ALL game variables at the start of a new game.
            // Reset health and enemy stats.
            panther = 50;
            playerHealth = 100;
            // Reset all boolean flags.
            combat = false;
            hasKey = false;
            hasTorch = false;
            treasureFound = false;
            hasSword = false;
            hasPotion = false;
            stickBroken = false;
            villageFound = false;
            victory = false;
            // Reset inventory.
            Array.Clear(inventory, 0, inventory.Length);
            itemCount = 0;
            // Reset ALL scene counters.
            shoreCount = 0;
            jungleCount = 0;
            deepJungleCount = 0;
            shipwreckCount = 0;
            villageCount = 0;
            // String input variables.
            inspectSound = "";
            PlayGameMusic();
            string continueGame;
            Console.Write("Loading");
            Loading();
            ClearAndKeepTitle();
            Console.Write("Please enter your name for your character: ");
            charName = Console.ReadLine()!;
            while (charName == null) // Ensure character name is not empty.
            {
                Console.Write("Answer can't be empty...please type character name:");
                charName = Console.ReadLine()!;
            }
            Console.WriteLine($"Your character name is: {charName}"); // Display the character name.
            Console.Write("Would you like to continue?\n Type yes or press enter to cancel: "); // Confirm to continue game.
            continueGame = Console.ReadLine()!;
            while (continueGame != "yes") // Loop until user confirms to continue.
            {
                Console.Write("PLEASE WAIT");
                Loading();
                Console.WriteLine("Please enter your name for your character: ");
                charName = Console.ReadLine()!;   
                Console.Write("Would you like to continue?\nType yes or press enter to cancel: ");
                continueGame = Console.ReadLine()!;                 
            }
            gameState = 2; // Set game state to start scene 1.
            Console.Write("Game Loading");
            Loading();
        } 

        static string SaveFile() // Save game method.
        {
            ClearAndKeepTitle();
            string existingSaveName = "";
            if (!Directory.Exists(savePath)) // Ensure Saves directory exists.
            {
                Directory.CreateDirectory(savePath);
            }
            Console.WriteLine("----SAVE SLOTS----"); // Display save slots.
            for (int i = 1; i <= 3; i++) // Check and display all 3 save slots
            {
                string slotFile = Path.Combine(savePath, $"savefile{i}.txt"); // Path to save slot file.
                if (File.Exists(slotFile)) // If save file exists, read and display save name.
                {
                    using (StreamReader reader = new StreamReader(slotFile)) // Read save file.
                    {
                        existingSaveName = reader.ReadLine();
                        Console.WriteLine($"Slot {i}: {existingSaveName} (Occupied)"); // Display occupied slot with save name.
                    }
                }
                else
                {
                    Console.WriteLine($"Slot {i}: Empty"); // Display empty slot.
                }
            }
            
            Console.WriteLine("\nPress '1', '2' or '3' to select a slot to save your game."); // Prompt user to select save slot.
            Console.WriteLine("Press 'q' to return to the menu without saving."); // Option to cancel saving.
            Console.WriteLine("**Warning: Saving in an occupied slot will overwrite existing data.**"); // Warning about overwriting.
            Console.Write("Enter your choice (1-3): ");
            string choice = Console.ReadLine();
            string saveName = "";
            string saveSlot = "";
            switch (choice)
            {
                case "1":
                    saveSlot = "savefile1.txt"; // Assign save slot 1 file name.
                    Console.WriteLine("**You have selected Save Slot 1**");
                    break;
                case "2":
                    saveSlot = "savefile2.txt"; // Assign save slot 2 file name.
                    Console.WriteLine("**You have selected Save Slot 2**");
                    break;
                case "3":
                    saveSlot = "savefile3.txt"; // Assign save slot 3 file name.
                    Console.WriteLine("**You have selected Save Slot 3**");
                    break;
                case "q":
                    Console.WriteLine("Returning to menu without saving..."); // Option to cancel saving.
                    Loading();
                    MainMenu();
                    break;
                default:
                    Console.WriteLine("Invalid input, returning to menu without saving."); // Handle invalid input.
                    Loading();
                    MainMenu();
                    break;
            }
            string saveFile = Path.Combine(savePath, saveSlot); // Full path to selected save file.            
            if (File.Exists(saveFile)) // Check if file exists and warn about overwrite
            {
                Console.WriteLine("\n**This will overwrite your existing save file!**"); // Warning message.
                using (StreamReader reader = new StreamReader(saveFile)) // Read existing save name.
                {
                    existingSaveName = reader.ReadLine(); // Read save name from file.
                    Console.WriteLine($"Current save: {existingSaveName}"); // Display existing save name.
                }
                Console.Write("Are you sure you want to overwrite? (yes/no): "); // Confirm overwrite.
                string confirm = Console.ReadLine().ToLower();
                if (confirm != "yes")
                {
                    Console.WriteLine("Save cancelled, returning to menu..."); // Cancel saving if not confirmed.
                    Loading();
                    MainMenu();
                }
            }
            Console.Write("\nPlease name your save file: "); // Prompt for save file name.
            saveName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(saveName)) // Use default name if none provided.
            {
                saveName = $"Save_{DateTime.Now:yyyyMMdd_HHmmss}"; // Default save name with timestamp.
                Console.WriteLine($"Using default name: {saveName}"); // Inform user of default name.
            }
            // Save game state
            Console.WriteLine("\nSaving Game...");
            Loading();
            try // Try-catch block for error handling during save.
            {
                using (StreamWriter writer = new StreamWriter(saveFile, false)) // Write to save file.
                {   // Write all game variables to file.
                    writer.WriteLine(saveName); // Saved title slot from user (not filename).
                    writer.WriteLine(charName);
                    writer.WriteLine(playerHealth);
                    writer.WriteLine(panther);
                    writer.WriteLine(hasKey);
                    writer.WriteLine(hasTorch);
                    writer.WriteLine(treasureFound);
                    writer.WriteLine(hasSword);
                    writer.WriteLine(hasPotion);
                    writer.WriteLine(stickBroken);
                    writer.WriteLine(combat);
                    writer.WriteLine(victory);
                    writer.WriteLine(itemCount);
                    for (int i = 0; i < inventory.Length; i++) // Save inventory items in for loop.
                    {
                        writer.WriteLine(inventory[i] ?? "null"); // Write item or "null" if empty.
                    }
                    writer.WriteLine(gameState);
                    writer.WriteLine(shoreCount);
                    writer.WriteLine(jungleCount);
                    writer.WriteLine(shipwreckCount);
                    writer.WriteLine(villageCount);
                    writer.WriteLine(inspectSound);
                }
                Console.WriteLine("Game Saved Successfully!"); // Confirm successful save.
                Console.WriteLine("\nPress ENTER to continue...");
                ConsoleKeyInfo enter;
                do
                {
                    enter = Console.ReadKey(true);
                } while (enter.Key != ConsoleKey.Enter);
            }
            catch (Exception ex)
            {   // Catch block for handling errors during save.
                Console.WriteLine($"Error saving game: {ex.Message}");
                Console.WriteLine("Save failed, returning to menu...");
                Loading();
                return "Error";
            }
            
            return saveFile;
        }
        static void ContinueGame() // Continue game from save slots.
        {
            string existingSaveName = "";
            ClearAndKeepTitle();
            if (!Directory.Exists(savePath)) // Ensure Saves directory exists
            {
                Directory.CreateDirectory(savePath); // Create Saves directory if it doesn't exist.
                Console.WriteLine("No saved games found, returning to menu.");
                Loading();
                gameState = 9;
                return;
            }
            Console.WriteLine("----LOAD GAME----\n");
            Console.WriteLine("Select a save slot:"); // Display save slots.
            bool hasAnySave = false;
            for (int i = 1; i <= 3; i++) // Check and display all 3 save slots
            {
                string slotFile = Path.Combine(savePath, $"savefile{i}.txt"); // Path to save slot file.
                if (File.Exists(slotFile)) // If save file exists, read and display save name.
                {
                    try // Try-catch block for error handling during StreamReader.
                    {
                        using (StreamReader reader = new StreamReader(slotFile))
                        {
                            existingSaveName = reader.ReadLine();
                            string charNameInSave = reader.ReadLine();
                            Console.WriteLine($"Slot {i}: {existingSaveName} - Character: {charNameInSave}"); // Display occupied slot with save name and character name.
                            hasAnySave = true;
                        }
                    }
                    catch // Catch block for handling corrupted save files.
                    {
                        Console.WriteLine($"Slot {i}: Corrupted Save File"); // Indicate corrupted save file.
                    }
                }
                else
                {
                    Console.WriteLine($"Slot {i}: Empty"); // Indicate empty save slot.
                }
            }
            if (!hasAnySave) // If no saves found, return to menu.
            {
                Console.WriteLine("\nNo saved games found, returning to menu.");
                Loading();
                MainMenu();
            }
            Console.WriteLine("\nPress '1', '2' or '3' to select a slot to load your game."); // Prompt user to select save slot.
            Console.WriteLine("Press 'q' to return to the menu without loading."); // Option to return to menu without loading.
            Console.Write("Enter your choice (1-3): ");
            string choice = Console.ReadLine();
            string continueFile = ""; // Variable to store the path of the selected save file.
            switch (choice)
            {
                case "1":
                    continueFile = Path.Combine(savePath, "savefile1.txt"); // Path to save slot 1.
                    break;
                case "2":
                    continueFile = Path.Combine(savePath, "savefile2.txt"); // Path to save slot 2.
                    break;
                case "3":
                    continueFile = Path.Combine(savePath, "savefile3.txt"); // Path to save slot 3.
                    break;
                case "q":
                    MainMenu(); // Return to menu without loading.
                    return;
                default:
                    Console.WriteLine("Invalid input, returning to menu without loading.");
                    Loading();
                    MainMenu(); 
                    return;
            }
            if (!File.Exists(continueFile)) // Check if the selected save file exists
            {
                Console.WriteLine("No saved game found in this slot, returning to menu.");
                Loading();
                MainMenu(); // Return to menu without loading.
                return;
            }
            Console.WriteLine("\nLoading Game");
            Loading();
            try // Try-catch block for error handling during load.
            {
                using (StreamReader reader = new StreamReader(continueFile))
                {   // Read all game variables from file.
                    existingSaveName = reader.ReadLine(); // Save name (not used, just read).
                    charName = reader.ReadLine(); // Load character name.
                    playerHealth = int.Parse(reader.ReadLine());
                    panther = int.Parse(reader.ReadLine());
                    hasKey = bool.Parse(reader.ReadLine());
                    hasTorch = bool.Parse(reader.ReadLine());
                    treasureFound = bool.Parse(reader.ReadLine());
                    hasSword = bool.Parse(reader.ReadLine());
                    hasPotion = bool.Parse(reader.ReadLine());
                    stickBroken = bool.Parse(reader.ReadLine());
                    combat = bool.Parse(reader.ReadLine());
                    victory = bool.Parse(reader.ReadLine());
                    itemCount = int.Parse(reader.ReadLine());
                    for (int i = 0; i < inventory.Length; i++) // Load inventory
                    {
                        string item = reader.ReadLine();
                        inventory[i] = (item == "null" || string.IsNullOrWhiteSpace(item)) ? null : item; // Assign null if "null" or empty, else assign item.
                    }
                    gameState = int.Parse(reader.ReadLine());
                    shoreCount = int.Parse(reader.ReadLine());
                    jungleCount = int.Parse(reader.ReadLine());
                    shipwreckCount = int.Parse(reader.ReadLine());
                    villageCount = int.Parse(reader.ReadLine());
                }
                Console.WriteLine("\nGame Loaded Successfully!"); // Confirm successful load.
                Console.WriteLine($"Welcome back, {charName}!");
                Console.Write("Continuing The Game...One Moment");
                Loading();
                PlayGameMusic();
                SceneChanges(); // Proceed to the loaded game state.
            }
            catch (Exception ex) // Catch block for handling errors during load.
            {
                Console.WriteLine($"\nError loading save file: {ex.Message}");
                Console.WriteLine("The save file may be corrupted or incompatible.");
                Console.WriteLine("Returning to menu...");
                Loading();
                gameState = 9;
            }
        }
        static void DrinkPotion()
        {
            int tempHealth = 0; // Initialize temporary health variable.
            ConsoleKeyInfo enter;
            if (playerHealth == 100)
            {
                Console.WriteLine("Your health is already full, you can use the potion later if needed.");
            }
            else
            {
            Console.WriteLine("Would you like to drink it now to restore some health? (yes/no): ");
            string drinkNow = Console.ReadLine()!.ToLower();
            while (drinkNow != "yes" && drinkNow != "no")
                {
                    Console.Write("Invalid input. Please type 'yes' or 'no': ");
                    drinkNow = Console.ReadLine()!.ToLower();
                }
                if (drinkNow == "yes")
                {
                    Console.WriteLine("You drink the health potion and restore some health!");
                    int potionHealAmount = new Random().Next(25, 51); // Random heal between 25 and 50
                    playerHealth += potionHealAmount; // Adjust the amount of health restored as needed
                    tempHealth = potionHealAmount;
                    if (playerHealth > 100)
                    {
                        playerHealth = 100; // Cap health at 100
                        Console.WriteLine("Your health is now full at 100 points!");
                    }
                    hasPotion = false;
                    // Remove potion from inventory
                    for (int i = 0; i < itemCount; i++)
                    {
                        if (inventory[i] == "Health Potion")
                        {
                            // Shift items down to remove the potion
                            for (int j = i; j < itemCount - 1; j++)
                            {
                                inventory[j] = inventory[j + 1];
                            }
                            inventory[itemCount - 1] = null!; // Clear the last item.
                            itemCount--;
                            break;
                        }
                    }
                }
                else
                {
                    Console.Write("You decide to save the potion for later.");
                    Loading();
                    Console.Write("Press ENTER to continue");
                    do
                    {
                        enter = Console.ReadKey(true);
                    } while (enter.Key != ConsoleKey.Enter);
                    return;
                }
                RefreshStats();
                Console.WriteLine($"\n{charName} restored {tempHealth} health points!"); // Inform player of health restored.
                Console.WriteLine($"\n**Your health is now {playerHealth} points.**"); // Display current health.
                Console.Write("Press ENTER to continue");
                do
                {
                    enter = Console.ReadKey(true);
                } while (enter.Key != ConsoleKey.Enter);
            }
        }
        static void Scene1() // Washed up on shore scene. Scene 1.
        {   
            string choice = "";
            InGameHeader();            
            if (shoreCount == 0)
            {
                Console.Write("You awaken");
                Loading();
                Console.WriteLine("--What has happened to me?--");
                Console.Write("\nYou look around and see you are washed ashore on a beach");
                Loading();
                Console.Write("\nYou see a dense jungle ahead of you");
                Loading();
            }
            do
            {
                bool foundPotion = new Random().Next(1, 101) <= 10; // 10% chance to find potion.
            
                if (shoreCount > 0)
                {
                    Console.Write("You return to the beach");
                    Loading();
                    Console.Write("The waves crash against the shore as you take a moment to rest");
                    Loading();
                    if (foundPotion && !hasPotion && itemCount <= 3)
                    {
                        Console.WriteLine("While resting, you notice a bottle lying on the ground...lodged in the sand.");
                        Console.WriteLine("**You have obtained a Health Potion!**");
                        hasPotion = true;
                        inventory[itemCount] = "Health Potion";
                        itemCount++;
                        RefreshStats();
                        DrinkPotion();
                    }  
                }
                shoreCount++;
                do
                {
                    Console.WriteLine("\n\nWhat do you do?");
                    Console.WriteLine("1. Explore the jungle");
                    Console.WriteLine("2. Walk along the beach");
                    Console.WriteLine("3. Explore the shipwreck");
                    Console.Write("\nType and enter 'q' for menu\nSelect your choice (1-3): ");
                    choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            gameState = 3;
                            break;
                        case "2":
                            gameState = 5;
                            break;
                        case "3":
                            gameState = 4;
                            break;
                        case "q":
                            KeyToContinue();
                            break;
                        default:
                            choice = "default"; // Set choice to default to trigger invalid input message.
                            Console.WriteLine("Invalid input, try again!");
                            break;
                    }
                   
                } while (choice == "q" && option != 5 || choice == "default"); // Loop back to menu options after sub menu.
            } while (playerHealth > 0 && gameState == 2);
            if (playerHealth <= 0)
            {
                GameOver();
                gameState = 9;
            }
        }
        static void Scene2()// Jungle exploration scene. Scene 2.
        {
            InGameHeader();
            if (jungleCount == 0)
                {
                    jungleCount++;
                    Console.WriteLine("-I need to find out what lies in the depths of this jungle...-");
                    Thread.Sleep(2000);
                    Console.WriteLine("-My survival counts on it...-");
                    Thread.Sleep(2000);
                }
            do
            {
            string choice;
            if (!combat) // First time entering jungle.
            {   
                bool combatEncounter = new Random().Next(1, 101) <= 25; // 25% chance for combat encounter.
                bool initiativeChance = new Random().Next(1, 101) <= 50; // 50% chance to hear sound.
                if (combatEncounter) // Trigger combat encounter.
                {
                    combat = true;
                    Console.Write("As you step into the jungle");
                    Loading();
                    Console.WriteLine("\n--The thick foliage makes it hard to see--");
                    Thread.Sleep(2000);
                    Console.WriteLine("--Suddenly, a panther leaps out from the bushes!--");
                    Thread.Sleep(2000);
                    Console.WriteLine("--I need to defend myself!--");
                    Thread.Sleep(2000);
                    Console.Write("\nThe panther lunges at you!");
                    Loading();
                    Console.WriteLine("\n--Prepare for combat!--");
                    Thread.Sleep(2000);
                    if (initiativeChance)
                    {
                        inspectSound = "Stealth"; // Player attacks first.
                    }
                    else
                    {
                        inspectSound = "Ignore"; // Panther attacks first.
                    }
                    Console.WriteLine("\nPress ENTER to continue to combat...");
                    ConsoleKeyInfo enter;
                    do
                    {
                        enter = Console.ReadKey(true);
                    } while (enter.Key != ConsoleKey.Enter);
                    Combat(); // Enter combat scene.
                    break;
                }
                else if (!combatEncounter) // No combat encounter.
                {
                    if (jungleCount == 1)
                    {   
                        jungleCount++;
                        Console.Write("You step into the jungle");
                        Loading();
                        Console.WriteLine("--The thick foliage makes it hard to see--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--I need to stay alert...--");
                        Thread.Sleep(2000);
                        Console.Write("\n**CRACK!**");
                        Loading();
                        Console.WriteLine("\n--What the hell was that?--You hear a loud snap of a branch breaking nearby...");
                        Thread.Sleep(2000);
                    }
                    else if (jungleCount > 1)
                    {
                        jungleCount++;
                        Console.Write("You venture deeper into the jungle");
                        Loading();
                        Console.WriteLine("--The dense trees surround you--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--I need to stay alert...--");
                        Thread.Sleep(2000);
                        Console.Write("\n**Snap**");
                        Loading();
                        Console.WriteLine("\n--What was that?--You hear a loud snap of a branch breaking nearby...");
                        Thread.Sleep(2000);
                    }
                do{
                    Console.WriteLine("\n\nWhat do you do?");
                    Console.WriteLine("1. Stealthily inspect the sound");
                    Console.WriteLine("2. Ignore it and continue deeper into the jungle"); 
                    Console.WriteLine("3. Return to the beach");
                    Console.Write("\nType and enter 'q' for menu\nSelect your choice (1-3): ");
                    choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            inspectSound = "Stealth";
                            gameState = 6;
                            
                            break;
                        case "2":
                            inspectSound = "Ignore";
                            gameState = 6;
                            break;
                        case "3":
                            gameState = 2;
                            break;
                        case "q":
                            KeyToContinue();
                            break;
                        default:
                            Console.WriteLine("Invalid input, try again!");
                            break;
                    }
                    break;
                } while (choice == "q" && option != 5); // Loop back to menu options after sub menu.
                }
            }
            else // Returning to jungle after having combat.
            {
                bool foundPotion = new Random().Next(1, 101) <= 10; // 10% chance to find potion.
                bool foundTorch = new Random().Next(1, 101) <= 20; // 20% chance to find torch.
                Console.Write("You return to the jungle");
                Loading();
                Console.Write("\nThe dense trees surround you as you make your way back in");
                Loading();
                if (foundPotion && !hasPotion || foundTorch && !hasTorch) // Check if found potion or torch in inventory.
                {
                    if (foundPotion && !hasPotion)
                    {
                    Console.WriteLine("While exploring, you find a health potion lying on the ground!");
                    Console.WriteLine("**You have obtained a Health Potion!**");
                    hasPotion = true;
                    inventory[itemCount] = "Health Potion";
                    itemCount++;
                    RefreshStats();
                    DrinkPotion();
                    }
                    else if (foundTorch && !hasTorch)
                    {
                    Console.WriteLine("While exploring, you find a torch lying on the ground!");
                    Console.WriteLine("**You have obtained a Torch!**");
                    hasTorch = true;
                    inventory[itemCount] = "Torch";
                    itemCount++;
                    RefreshStats();
                    }
                }
                jungleCount++;
                do
                {
                    Console.WriteLine("\n\nWhat do you do?");
                    Console.WriteLine("1. Explore deeper into the jungle"); 
                    Console.WriteLine("2. return to the beach");
                    Console.Write("\nType and enter 'q' for menu\nSelect your choice (1-2): ");
                    choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            gameState = 7;
                            break;
                        case "2":
                            gameState = 2;
                            break;
                        case "q":
                            KeyToContinue();
                            break;
                        default:
                            Console.WriteLine("Invalid input, try again!");
                            break;
                    }
                    break;
                } while (choice == "q" && option != 5); // Loop back to menu options after sub menu.
            }
            } while (playerHealth > 0 && gameState == 3);
            if (playerHealth <= 0)
            {
                GameOver();
                gameState = 9;
            }
        }
        // Shipwreck exploration scene. Scene 3.
        static void Scene3()
        {
            do
            {
                bool foundPotion = new Random().Next(1, 101) <= 10; // 10% chance to find potion.
                InGameHeader();
                if (shipwreckCount > 1) // Multiple visits
                {
                    ClearAndKeepTitle();
                    Console.Write("You explore the shipwreck once more");
                    Loading();
                    if (foundPotion && !hasPotion && itemCount < 3) // less than 3 items, no potion, found potion 10% chance.
                    {
                        Console.WriteLine("While exploring, you find a health potion lying on the ground!");
                        Console.WriteLine("**You have obtained a Health Potion!**");
                        hasPotion = true;
                        inventory[itemCount] = "Health Potion";
                        itemCount++;
                        RefreshStats();
                        DrinkPotion();
                    }
                    else
                    {
                        Console.WriteLine("--It is too dangerous to go back in there--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--I should probably just leave it alone--");
                        Thread.Sleep(2000);
                    }
                    
                    Console.Write($"{charName} exits the shipwreck and returns to the beach.");
                    KeyToContinue();
                    ClearAndKeepTitle();
                    Console.Write("Loading");
                    Loading();
                    shipwreckCount++; // Increment shipwreck visit count.
                    gameState = 2;
                    break; // Exit the loop.
                }
                else if (shipwreckCount == 1) // Second visit
                {
                    Console.Write("You return to the shipwreck");
                    Loading();
                    Console.WriteLine("--I need to be more careful this time--");
                    Thread.Sleep(2000);
                    Console.Write($"{charName} carefully navigates through the shipwreck, avoiding any weak spots.");
                    Loading();
                    Console.Write("\nAfter a thorough search, you fall a couple times, taking some damage.");
                    Loading();
                    Console.WriteLine("\n\n**You take 10 points of damage from your falls**");
                    playerHealth -= 10;
                    
                    if (playerHealth <= 0)
                    {
                        playerHealth = 0;
                        RefreshStats();
                        Console.WriteLine("\n\nYou have been defeated by...falling in a shipwreck...ouch.");
                        Console.WriteLine("Press ENTER to return to continue...");
                        ConsoleKeyInfo enter;
                        do
                        {
                            enter = Console.ReadKey(true);
                        } while (enter.Key != ConsoleKey.Enter);
                        break;
                    }
                    
                    Console.WriteLine($"\n**Your health is now {playerHealth} points.**");
                    RefreshStats();
                    Console.WriteLine("Despite the setbacks, you find a gleaming sword hidden among the wreckage.");
                    Console.WriteLine("\n**You have obtained a Sword!**");
                    
                    if (itemCount < 3) // Inventory check
                    {
                        hasSword = true;
                        inventory[itemCount] = "Sword";
                        itemCount++;
                        RefreshStats();
                    }
                    else // Inventory full condition.
                    {
                        Console.WriteLine("**You have no room in your inventory!**");
                        Console.WriteLine("**To make space for the Sword, a Health Potion will be removed from your inventory.**");
                        Console.WriteLine("Would you like to proceed? (yes/no): ");
                        string proceed = Console.ReadLine()!.ToLower();
                        while (proceed != "yes" && proceed != "no") // Input validation.
                        {
                            Console.Write("Invalid input. Please enter 'yes' or 'no': ");
                            proceed = Console.ReadLine()!.ToLower();
                        }
                            if (proceed != "yes") // Player denies removal of potion.
                            {
                                Console.WriteLine("You decide not to pick up the sword and exit the shipwreck.");
                                Loading();
                                Console.WriteLine($"{charName} exits the shipwreck and returns to the beach.");
                                Loading();
                                KeyToContinue();
                                shipwreckCount++; 
                                gameState = 2;
                                break; // Break out of the loop. 
                            }
                            else // Player agrees to removal of potion.
                            {
                                hasSword = true;
                                Console.WriteLine("**The Sword has been added to your inventory. A Health Potion has been removed to make space.**");
                                for (int i = 0; i < itemCount; i++)
                                {
                                    if (inventory[i] == "Health Potion")
                                    {
                                        // Shift items down to remove the potion
                                        for (int j = i; j < itemCount - 1; j++)
                                        {
                                            inventory[j] = inventory[j + 1];
                                        }
                                    inventory[itemCount - 1] = null!; // Clear the last item.
                                    itemCount--;
                                    break;
                                    }
                                }
                            }
                    }
                
                    Loading();
                    Console.WriteLine($"{charName} exits the shipwreck and returns to the beach.");
                    Loading();
                    KeyToContinue();
                    shipwreckCount++; 
                    gameState = 2;
                    break; // Break out of the loop. 
                }
                else // First visit (shipwreckCount == 0)
                {
                    Console.WriteLine("-I wonder what caused the shipwreck-");
                    Thread.Sleep(2000);
                    Console.WriteLine("-If Only I could remember...-");
                    Thread.Sleep(2000);
                    Console.Write($"{charName} enters the shipwreck, the creaking wood makes you nervous as you manage your way in the dark");
                    Loading();
                    Console.Write("\nSuddenly, you hear the planks give way beneath you");
                    Loading();
                    Console.Write("\nYou fall into the depths of the shipwreck, landing in a flooded compartment");
                    Loading();
                    Console.WriteLine("\n\n**You take 25 points of fall damage as you hit your head on a piece of debris**");
                    Loading();
                    playerHealth -= 25;
                    
                    if (playerHealth <= 0)
                    {
                        playerHealth = 0;
                        RefreshStats();
                        Console.WriteLine("\n\nYou have been defeated by...falling into a shipwreck...ouch.");
                        Console.WriteLine("Press ENTER to return to continue...");
                        ConsoleKeyInfo key;
                        do
                        {
                            key = Console.ReadKey(true);
                        } while (key.Key != ConsoleKey.Enter);
                        break; // Break out of the loop for game over. 
                    }
                    
                    Console.WriteLine($"\n**Your health is now {playerHealth} points.**");
                    Console.WriteLine("--Damn! I need to be more careful....--");
                    Console.WriteLine("You gather yourself and look around the compartment, you find a small inventory box with a torch in it.");
                    Console.WriteLine("\n**You have obtained a Torch!**");
                    
                    if (itemCount < 3) // Condition if inventory has space. 
                    {
                        hasTorch = true;
                        inventory[itemCount] = "Torch";
                        itemCount++;
                        RefreshStats();
                    }
                    else
                    {
                        Console.WriteLine("\n**Your inventory is full! You cannot carry the torch.**");
                    }
                    
                    Console.Write("Press ENTER to continue...");
                    ConsoleKeyInfo enter;
                    do
                    {
                        enter = Console.ReadKey(true);
                    } while (enter.Key != ConsoleKey.Enter);
                    Console.Write("\nYou exit the shipwreck and return to the beach");
                    Loading();
                    shipwreckCount++; // Shipwreck visit count increment. 
                    gameState = 2;
                    break; // Break out of the loop. 
                }
                
            } while (playerHealth > 0 && gameState == 4);
            
            if (playerHealth <= 0)
            {
                GameOver();
            }
        }
        static void Scene4() // The cave scene. Scene 4.
        {
            do
            {
            InGameHeader();
            Console.Write($"{charName} walks along the shoreline");
            Loading();
            Console.WriteLine("--This seems like an Island I am trapped on....--");
            Thread.Sleep(2000);
            Console.WriteLine("--I better keep going to try to find shelter...or at least something...--");
            Thread.Sleep(2000);
            Console.Write($"{charName} comes across a small cave entrance hidden behind some rocks.");
            Loading();
            if (!hasTorch)
            {
                Console.WriteLine("The cave is too dark to enter safely.");
                Loading();
                Console.WriteLine("You decide to head back to the beach to find a light source.");
                gameState = 2;
                break; // Exit the loop to return to beach.
            }
            else
            {
                Console.Write("\nThe cave is too dark to enter safely.");
                Loading();
                Console.WriteLine("--Oh wait a minute!!! That's right I find that torch I picked up earlier--");
                Console.WriteLine("--Maybe I can use it to light up the cave entrance--");
                Console.Write("Would you like to use the torch to enter the cave? (yes/no): ");
                string useTorch = Console.ReadLine()!.ToLower();
                if (useTorch == "yes")
                {
                    Console.WriteLine($"{charName} decides to use the torch to light up the cave entrance.");
                    Loading();
                    RemoveTorchFromInventory();
                    RefreshStats();    
                }
                else
                {
                    Console.WriteLine("You decide not to use the torch and head back to the beach.");
                    Loading();
                    Console.Write($"{charName} returns to the beach near the shipwreck.");
                    Loading();
                    KeyToContinue();
                    gameState = 2;
                    break; // Exit the loop to return to beach.
                }
                Console.Write("\nUsing the torch, you light up the cave entrance and venture inside.");
                Loading();
                Console.Write("\nInside the cave, you scramble to find your way through the darkness.");
                Loading();
                Console.Write("\nAfter navigating through the cave, you stumble upon a hidden treasure chest!");
                Loading();
                treasureFound = true;
                Console.WriteLine("The treasure chest is locked!");
                Console.Write("Would you like to pick up the treasure chest? (yes/no): ");
                string pickUp = Console.ReadLine()!.ToLower();
                while (pickUp != "yes" && pickUp != "no")
                    {
                        Console.Write("Invalid input. Please enter 'yes' or 'no': ");
                        pickUp = Console.ReadLine()!.ToLower();
                    }
                if (pickUp != "yes")
                {
                    Console.WriteLine($"{charName} decides to not pick up the chest.");
                    Loading();
                }
                else
                {
                    Console.WriteLine($"{charName} tries to pick up the treasure chest.");
                    Loading();
                    Console.WriteLine("As you try lifting the chest, you hear a crack.");
                    Console.WriteLine($"{charName} realizes the chest is too heavy to carry....");
                    Console.WriteLine("--OUCH!! MY BACK!! What the hell!!!-- ");
                    Console.WriteLine("\n\n**You take 5 points of damage from straining your back**");
                    playerHealth -= 5;
                    if (playerHealth < 0)
                    {
                        playerHealth = 0;
                        RefreshStats();
                        Console.WriteLine("\n\nYou have been defeated by...straining your back...really?");
                        Console.WriteLine("Press ENTER to return to continue...");
                        ConsoleKeyInfo enter;
                        do
                        {
                            enter = Console.ReadKey(true);
                        } while (enter.Key != ConsoleKey.Enter);
                        break;
                    }
                    else
                    {
                        Console.WriteLine($"\n**Your health is now {playerHealth} points.**");
                        RefreshStats();
                        KeyToContinue();
                    }
                }
                if (hasKey && treasureFound)
                {
                    Console.WriteLine("You use the key you found earlier to unlock the treasure chest.");
                    Loading();
                    Console.WriteLine("**You have unlocked the lost treasure of Aclazotz!**");
                    Console.WriteLine($"{charName} examines the treasure in the chest.");
                    Loading();
                    Console.WriteLine($"--I am rich!! OMG!!! I DON'T CARE I'M STILL LOST!!!\nI can't believe I found the lost treasure--");
                    Console.WriteLine("Congratulations! You have completed the game!");
                    Console.WriteLine("Thank you for playing!");
                    Console.WriteLine("\n\nPress ENTER to continue...");
                    ConsoleKeyInfo enter;
                    do
                    {
                        enter = Console.ReadKey(true);
                    } while (enter.Key != ConsoleKey.Enter);
                    victory = true;
                    Victory();
                    break; // Exit the loop to end game.
                } 
                else
                {
                    Console.WriteLine("You do not have the key to unlock the treasure chest.");
                    Loading();
                    Console.WriteLine("You decide to leave the treasure chest and head back to the beach.");
                    Loading();
                    Console.WriteLine("--I need to find that key first...--");
                    Thread.Sleep(2000);
                    Console.WriteLine("--Then I can come back for this treasure...--");
                    Thread.Sleep(2000);
                    KeyToContinue();
                    Console.WriteLine();
                    Console.WriteLine($"{charName} exits the cave.");
                    Loading();
                    Console.WriteLine("You return to the beach near the shipwreck.");
                    Loading();
                    Console.Write("Press ENTER to continue...");
                    ConsoleKeyInfo enter;
                    do
                    {
                        enter = Console.ReadKey(true);
                    } while (enter.Key != ConsoleKey.Enter);
                    Loading();
                    gameState = 2;
                    break; // Exit the loop to return to beach.
                }
            }
        } while (playerHealth > 0 && gameState == 5);
            if (playerHealth <= 0)
            {
                GameOver();
                gameState = 9;
            }
        }
        static void Scene5() // Initiative combat trigger jungle scene. Scene 5.
        {
            do
            {
            bool foundTorch = new Random().Next(1, 101) <= 20; // 20% chance to find torch.
            InGameHeader();
            if (!combat)
            {
                bool combatEncounter = new Random().Next(1, 101) <= 40; // 40% chance for combat encounter.
                if (combatEncounter && inspectSound == "Ignore") // Trigger combat encounter.
                {
                    Console.Write("You begin to run deeper into the jungle");
                    Loading();
                    Console.Write("\nYou hear a horrifying growling behind you as it chases after you");   
                    Loading();
                    Console.Write("\nSuddenly, you trip over a root and fall to the ground");
                    Loading();
                    Console.Write("\nThe panther leaps at you, ready to attack");  
                    Console.WriteLine("\n--Prepare for combat!--");
                    Thread.Sleep(2000);
                    Console.WriteLine("\nPress ENTER to continue to combat...");
                    ConsoleKeyInfo enter;
                    do
                    {
                        enter = Console.ReadKey(true);
                    } while (enter.Key != ConsoleKey.Enter);
                    Combat();
                    break;
                }
                else if (combatEncounter && inspectSound == "Stealth") // Trigger combat encounter.
                {
                    Console.Write("As you stealthily inspect the sound");
                    Loading();
                    Console.Write("\nYou approach quietly, trying not to make any noise");
                    Loading();
                    Console.Write($"\n{charName}, you see a panther growling at some prey, ready to attack!");
                    Loading();
                    Console.Write("\nThe panther notices you and you lunge yourself towards it!");
                    Loading();
                    Console.WriteLine("\n--Prepare for combat!--");
                    Thread.Sleep(2000);
                    Console.WriteLine("\nPress ENTER to continue to combat...");
                    ConsoleKeyInfo enter;
                    do
                    {
                        enter = Console.ReadKey(true);
                    } while (enter.Key != ConsoleKey.Enter);
                    Combat();
                    break;
                }
            }
            else
            {
                if (villageFound)
                {
                    Console.Write($"{charName} returns to the path deep in the jungle near the abandoned village.");
                    Loading();
                    gameState = 7;
                    break;
                }
                else
                {
                    deepJungleCount++;
                    if (deepJungleCount > 1) // Multiple visits.
                    {
                        Console.Write($"{charName}, feeling a rush of adrenaline, runs deeper into the jungle.");
                        Loading();
                        Console.Write("\nThe dense foliage surrounds you as you navigate through the thick underbrush.");
                        Loading();
                        Console.Write("\nYou hear distant sounds of wildlife, adding to the eerie atmosphere of the jungle.");
                        Loading();
                        Console.WriteLine("--I need to stay focused and keep moving...--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--I can't let my guard down...--");
                        Thread.Sleep(2000);
                        Console.Write("After hours of travelling through the jungle, you realise...");
                        Loading();
                        Console.Write("\nYou are right back where you started...the beach...");
                        Loading();
                        Console.WriteLine("--DAMN IT TO ALL HELL!!! I'M BACK HERE AGAIN, I NEED A DRINK!!!...--");
                        Console.Write("\nPress Enter to continue...");
                        ConsoleKeyInfo enter;
                        do
                        {
                            enter = Console.ReadKey(true);
                        } while (enter.Key != ConsoleKey.Enter);
                        gameState = 2;
                        break;
                    }
                    else // First visit.
                    {
                    Console.Write($"{charName}, You feel the adrenaline coursing through your veins as you follow the path deeper into the jungle.");
                    Loading();
                    Console.Write("\nThe dense foliage surrounds you, making it difficult to see more than a few feet ahead.");
                    Loading();
                    Console.Write("\nThe road ahead seems to twist and turn, leading you further into the unknown.");
                    Loading();
                    Console.Write($"\n{charName} pushes forward, determined to uncover the secrets hidden within the jungle.");
                    Loading();
                        Console.Write("\nAfter what feels like hours of trekking, you realise...");
                        Loading();
                        Console.Write("\nYou are right back where you started...the beach...");
                        Loading();
                        Console.WriteLine("--Ugh! This jungle is like a maze...I keep ending up back where I started...--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--I need to find a way out of here...--");
                        Thread.Sleep(2000);
                        Console.Write("Press Enter to continue...");
                        ConsoleKeyInfo enter;
                        do
                        {
                            enter = Console.ReadKey(true);
                        } while (enter.Key != ConsoleKey.Enter);
                        gameState = 2;  
                        break;
                }
                }
 
            }
        }
        while (playerHealth > 0 && gameState == 6);
            if (playerHealth <= 0)
            {
                GameOver();
                gameState = 9;
            }
        }
        static void Scene6() // Running deeper into jungle scene and Village discovery. Scene 6.
        {   
            do
            {
            bool foundPotion = new Random().Next(1, 101) <= 15; // 15% chance to find potion.
            bool foundTorch = new Random().Next(1, 101) <= 15; // 15% chance to find torch.
            bool foundVillage = new Random().Next(1, 101) <= 50; // 50% chance to find village.
            InGameHeader();
                    if (villageCount == 0)
                    {
                        villageCount++;
                        Console.Write($"{charName}, feeling a rush of adrenaline, runs deeper into the jungle.");
                        Loading();
                        Console.Write("\nThe dense foliage surrounds you as you navigate through the thick underbrush.");
                        Loading();
                        Console.Write("\nYou hear distant sounds of wildlife, adding to the eerie atmosphere of the jungle.");
                        Loading();
                        Console.WriteLine("--I need to stay focused and keep moving...--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--I can't let my guard down...--");
                        Thread.Sleep(2000);
                    }
                    else
                    {
                    villageCount++;
                    Console.Write($"{charName}, weary from the journey, you run deeper into the jungle.");
                    Loading();
                    Console.Write("\nYou push forward, determined to survive whatever dangers lie ahead.");
                    Loading();
                    }
                    if (!foundVillage && !villageFound)
                    {
                        villageCount++;
                        Console.Write($"{charName}, You feel the adrenaline coursing through your veins as you follow the path deeper into the jungle.");
                        Loading();
                        Console.Write("\nThe dense foliage surrounds you, making it difficult to see more than a few feet ahead.");
                        Loading();
                        Console.Write("\nThe road ahead seems to twist and turn, leading you further into the unknown.");
                        Loading();
                        Console.Write($"\n{charName} pushes forward, determined to uncover the secrets hidden within the jungle.");
                        Loading();
                        Console.Write("\nAfter what feels like hours of trekking, you realise...");
                        Loading();
                        Console.Write("\nYou are right back where you started...the beach...");
                        Loading();
                        Console.WriteLine("--Ugh! This jungle is like a maze...I keep ending up back where I started...--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--I need to find a way out of here...--");
                        Thread.Sleep(2000);
                        Console.Write("Press Enter to continue...");
                        ConsoleKeyInfo enter;
                        do
                        {
                            enter = Console.ReadKey(true);
                        } while (enter.Key != ConsoleKey.Enter);
                        gameState = 2;  
                    }
                    else
                    {
                        villageCount++;
                        villageFound = true;
                        Console.Write($"{charName}, continues your journey into the jungle.");
                        Loading();
                        Console.Write("\nYou continue your cautious advance, alert for any signs of danger.");
                        Loading();
                        if (!foundPotion && !hasPotion && itemCount <= 3)
                        {
                            Console.WriteLine("\nWhile exploring, you find a health potion lying on the ground!");
                            Console.WriteLine("**You have obtained a Health Potion!**");
                            hasPotion = true;
                            inventory[itemCount] = "Health Potion";
                            itemCount++;
                            RefreshStats();
                            DrinkPotion();
                        }
                    }
                    if (villageFound && hasKey)
                    {
                        if (foundTorch && !hasTorch && itemCount <=3)
                        {
                            Console.WriteLine("\nWhile exploring, you find a torch lying on the ground!");
                            Console.WriteLine("**You have obtained a Torch!**");
                            hasTorch = true;
                            inventory[itemCount] = "Torch";
                            itemCount++;
                            RefreshStats();
                        }
                        else
                        {
                        Console.WriteLine("--There's nothing more I can search here...--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--Maybe I should head back to the beach...--");
                        Thread.Sleep(2000);
                        gameState = 2;
                        }
                    }
                    else if (villageFound && !hasKey)
                    {
                        Console.Write("You notice trees marked with strange symbols, hinting at an ancient civilization.");
                        Loading();
                        Console.WriteLine("--OH! I didn't notice these markings before...--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--These symbols look ancient...maybe they lead to something important...--");
                        Thread.Sleep(2000);
                        Console.Write("\nFollowing the markings, you stumble upon an abandoned village hidden within the jungle.");
                        Loading();
                        Console.Write("You cautiously advance.");
                        Loading();
                        Console.Write("\nThe eerie silence of the abandoned village sends shivers down your spine.");
                        Loading();
                        Console.Write("\nYou decide to explore the village once more, hoping to find something useful.");
                        Loading();
                        Console.Write("\nYou continue searching for anything of value.");
                        Loading();
                        Console.Write($"\n {charName} looks into another home in the village.");
                        Loading();
                        Console.Write("Press Enter to continue...");    
                        ConsoleKeyInfo enter;
                        do
                        {
                            enter = Console.ReadKey(true);
                        } while (enter.Key != ConsoleKey.Enter);
                        InGameHeader();
                        Console.WriteLine("--This place still gives me the creeps...I really hate jumpscares...--");
                        Thread.Sleep(2000);
                        Console.WriteLine("--Wait a minute...what's that over there?--");
                        Thread.Sleep(2000);
                        Console.Write("\nAt the corner of your eye, you see something moving.");
                        Loading();
                        Console.Write("\nYou approach the source of the movement and.");
                        Loading();
                        Console.Write("\nAHHHHHHH!!!! A JUMPSCARE!!! I HATE SNAKES!!!!");
                        Loading();
                        Console.Write("\nThe snake takes a bite out of you.");
                        Loading();
                        Console.Write("\n**You take 5 points of damage from the snake bite!**");
                        playerHealth -= 5;
                        if (playerHealth <= 0)
                        {
                            playerHealth = 0;
                            RefreshStats();
                            Console.WriteLine("\n\nYou have been defeated by the snake bite...");
                            Console.WriteLine("Press ENTER to return to continue...");
                            do
                            {
                                enter = Console.ReadKey(true);
                            } while (enter.Key != ConsoleKey.Enter);
                            break;

                        }
                        RefreshStats();
                        KeyToContinue();
                        Console.Write($"\n{charName} staggers back from the snake bite in pain.");
                        Loading();
                        Console.Write("\nYou move back and hit a cabinet behind you and it falls open, revealing an old chest inside.");
                        Loading();
                        Console.Write("\n\n**You take 10 points of damage from hitting the cabinet!**");
                        playerHealth -= 10;
                        if (playerHealth <= 0)
                        {
                            playerHealth = 0;
                            RefreshStats();
                            Console.WriteLine("\n\nYou have been defeated by the...cabinet...");
                            Console.WriteLine("Press ENTER to return to continue...");
                            do
                            {
                                enter = Console.ReadKey(true);
                            } while (enter.Key != ConsoleKey.Enter);
                            break;
                        }
                        RefreshStats();
                        Loading();
                        Console.Write("\nyou find an old looking chest covered in dust, damaged from years of neglect.");
                        Loading();
                        Console.Write("\nYou open the chest and find a rusty key inside.");
                        Loading();
                        if (itemCount <= 3)
                        {
                            hasKey = true;
                            Console.WriteLine("**You have obtained a Rusty Key!**");     
                            inventory[itemCount] = "Rusty Key";
                            itemCount++;
                            RefreshStats();
                            Console.Write("Press ENTER to continue...");
                            do
                            {
                                enter = Console.ReadKey(true);
                            } while (enter.Key != ConsoleKey.Enter);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("**You have no room in your inventory!**");
                            Console.WriteLine("**To make space for the Rusty Key, a Health Potion will be removed from your inventory.**");
                            Console.Write("Would you like to proceed? (yes/no): ");
                            string proceed = Console.ReadLine()!.ToLower();
                            while (proceed != "yes" && proceed != "no") // Input validation.
                            {
                                Console.Write("Invalid input. Please enter 'yes' or 'no': ");
                                proceed = Console.ReadLine()!.ToLower();
                            }
                            if (proceed != "yes") // Player denies removal of potion.
                            {
                                Console.WriteLine("**You chose not to remove a Health Potion. The Rusty Key was not added to your inventory.**");
                                KeyToContinue();
                                break;
                            }
                            else // Player agrees to removal of potion.
                            {
                                Console.WriteLine("**The Rusty Key has been added to your inventory. A Health Potion has been removed to make space.**");
                                for (int i = 0; i < itemCount; i++)
                                {
                                    if (inventory[i] == "Health Potion")
                                    {
                                        // Shift items down to remove the potion
                                        for (int j = i; j < itemCount - 1; j++)
                                        {
                                            inventory[j] = inventory[j + 1];
                                        }
                                        inventory[itemCount - 1] = null!; // Clear the last item.
                                        itemCount--;
                                        break;
                                    }
                                }
                            }
                            hasKey = true;
                            Console.WriteLine("**You have obtained a Rusty Key!**");     
                            inventory[itemCount] = "Rusty Key";
                            itemCount++;
                            RefreshStats();
                            Console.Write("Press ENTER to continue...");
                            do
                            {
                                enter = Console.ReadKey(true);
                            } while (enter.Key != ConsoleKey.Enter);
                            break;
                        }
                    }
            } while (playerHealth > 0 && gameState == 7);
            if (playerHealth <= 0)
            {
                GameOver();
            }
        }
        static void Combat() // Combat sequence function.
        {   
            combat = true;
            int roundCounter = 0;
            int turnOrder = 1; // 1 = Player's turn, 2 = Panther's turn.
            PlayBattleMusic();
            InGameHeader();
            Console.WriteLine("\n\nCOMBAT INITIATED!");
            Console.WriteLine("You must defeat the panther to survive!");
            if (inspectSound == "Stealth")
            {
                turnOrder = 1; // Player attacks first if coming from scene 5.
                Console.WriteLine("You Have the initiative! You attack first!");
            }
            else if (inspectSound == "Ignore")
            {
                turnOrder = 2; // Panther attacks first if coming from scene 6.
                Console.WriteLine("The panther has the initiative! You attack second!");
            }   
            KeyToContinue();
            Console.WriteLine("ARE YOU READY? (Press ENTER to begin)");
            ConsoleKeyInfo enter;
            do
            {
                enter = Console.ReadKey(true);
            } while (enter.Key != ConsoleKey.Enter);
            InGameHeader();
            PantherHealth();    
            while (playerHealth > 0 && panther > 0)
            {   
                int swordDamage = new Random().Next(5, 25);
                int pantherDamage = new Random().Next(5, 25);
                int punchDamage = new Random().Next(1, 5);
                int kickDamage = new Random().Next(1, 10);
                int stickDamage = new Random().Next(1, 20);
                bool stickBreaking = new Random().Next(1, 101) <= 30; // 30% chance of stick breaking.
                bool dodgeChance = new Random().Next(1, 101) <= 20; // 20% chances of dodging the attack.
                int tempDamage = 0;
                switch (turnOrder) // Turn order switch cases depending on scene entry.
                {
                    case 1:
                        if (hasSword) // Player has sword, attack options.
                        {
                            Console.WriteLine("\n\nATTACKS:"); 
                            Console.WriteLine("1. Sword Attack");
                            Console.WriteLine("2. Punch");
                            Console.WriteLine("3. Kick");
                            if (hasPotion)
                            {
                                Console.WriteLine("4. Use Health Potion");
                                Console.Write("\nSelect your attack (1-4): ");
                            }
                            else
                            {
                                Console.Write("\nSelect your attack (1-3): ");
                            }
                            string choice = Console.ReadLine();
                            switch (choice)
                            {
                                case "1":
                                    
                                    if (dodgeChance) // Panther dodges attack.
                                    {
                                        Console.WriteLine("The panther dodges your attack!");
                                    }
                                    else // Player hits panther.
                                    {   
                                        tempDamage = swordDamage;
                                        Console.WriteLine($"\nYou swing your sword and deal {tempDamage} damage to the panther!");
                                        panther -= tempDamage;
                                    }
                                    break;
                                case "2":
                                    if (dodgeChance) // Panther dodges attack.
                                    {
                                        Console.WriteLine("The panther dodges your attack!");
                                    }
                                    else // Player hits panther.
                                    {
                                        tempDamage = punchDamage;
                                        Console.WriteLine($"\nYou punch the panther and deal {tempDamage} damage!");
                                        panther -= tempDamage;
                                    }
                                    break;
                                case "3":
                                    if (dodgeChance) // Panther dodges the attack.
                                    {
                                        Console.WriteLine("The panther dodges your attack!");
                                    }
                                    else // Player hits panther.
                                    {
                                        tempDamage = kickDamage;
                                        Console.WriteLine($"\nYou kick the panther and deal {tempDamage} damage!");
                                        panther -= tempDamage;
                                    }
                                    break;
                                case "4":
                                    if (hasPotion) // Use health potion.
                                    {
                                        int potionHealAmount = new Random().Next(25, 51); // Heal amount between 25 and 50.
                                        Console.WriteLine("\nYou use a health potion and restore some health!");
                                        playerHealth += potionHealAmount; // Adjust the amount of health restored as needed
                                        hasPotion = false;
                                        if (playerHealth > 100) // Cap health at 100.
                                        {
                                            playerHealth = 100;
                                        }
                                        for (int i = 0; i < itemCount; i++) // Remove potion from inventory
                                        {
                                            if (inventory[i] != null && inventory[i].Contains("Health Potion"))
                                            {
                                                for (int j = i; j < itemCount - 1; j++) // Shift items down to remove the potion.
                                                {
                                                    inventory[j] = inventory[j + 1];
                                                }
                                                inventory[itemCount - 1] = null!; // Clear the last item.
                                                itemCount--;
                                                break;
                                            }
                                        }
                                        RefreshStats();
                                    }
                                    else
                                    {
                                        Console.WriteLine("No potions left!");
                                    }
                                    break;
                                default:
                                    Console.WriteLine("Invalid input, try again!");
                                    break;
                                }
                        }
                        else
                        {
                            if (roundCounter == 0) // First round without sword.
                            {   
                                Console.WriteLine("\n\nYou have no weapon! You find a sharp stick on the ground!");
                                roundCounter++;
                            }
                            else
                            {
                            Console.WriteLine("\n\nATTACKS:"); // Player has no sword, attack options.
                            if (!stickBroken) // Stick is not broken.
                            {
                                Console.WriteLine("1. Stick Jab Attack "); // Stick is usable during combat.
                            }
                            else
                            {
                                Console.WriteLine("1. Stick Jab Attack (Broken)"); // Stick is broken and unusable during combat.
                            }
                            Console.WriteLine("2. Punch");
                            Console.WriteLine("3. Kick");
                            Console.Write("\nSelect your attack (1-3): ");
                            string choice = Console.ReadLine();
                            switch (choice)
                            {
                                case "1":
                                    if (stickBroken) // Stick is broken, wasted turn.
                                    {
                                        Console.WriteLine("Your stick is broken and cannot be used to attack!");
                                    }
                                    else // Stick is not broken.
                                    {
                                        if (dodgeChance) // Panther dodges attack.
                                        {
                                            Console.WriteLine("The panther dodges your attack!");
                                        }
                                        else // Player hits panther.
                                        {
                                            if (stickBreaking && !stickBroken) // Stick breaks this turn.
                                            {
                                                Console.WriteLine("Oh no! Your stick broke during the combat....");
                                                Console.WriteLine("You can no longer use the stick to attack!");
                                                stickBroken = true;
                                            }
                                            else if (stickBroken) // Stick is broken.
                                            {
                                                Console.WriteLine("Your stick is broken and cannot be used to attack!");
                                            }
                                            else // Stick is not broken.
                                            {
                                                tempDamage = stickDamage;
                                                Console.WriteLine($"\nYou swing your stick and deal {tempDamage} damage to the panther!");
                                                panther -= tempDamage;
                                            }
                                        }
                                    }
                                    break;
                                case "2": // Player's punch attack.
                                    if (dodgeChance) // Player dodges attack.
                                    {
                                        Console.WriteLine("The panther dodges your attack!");
                                    }
                                    else // Player hits panther.
                                    {
                                        tempDamage = punchDamage;
                                        Console.WriteLine($"\nYou punch the panther and deal {tempDamage} damage!");
                                        panther -= tempDamage;
                                    }
                                    break;
                                case "3": // Player's kick attack.
                                    if (dodgeChance) // Player dodges attack.
                                    {
                                        Console.WriteLine("The panther dodges your attack!");
                                    }
                                    else // Player hits panther.
                                    {
                                        tempDamage = kickDamage;
                                        Console.WriteLine($"\nYou kick the panther and deal {tempDamage} damage!");
                                        panther -= tempDamage;
                                    }
                                    break;
                                default:
                                    Console.WriteLine("Invalid input, try again!");
                                    break;     
                            }
                            Console.WriteLine("Press ENTER to continue...");
                            do
                            {
                                enter = Console.ReadKey(true);
                            } while (enter.Key != ConsoleKey.Enter);
                            InGameHeader();
                            PantherHealth();
                            }
                        }
                        turnOrder = 2;
                        break;
                    case 2: // Panther's turn.
                        if (dodgeChance) // Player dodges attack.
                        {
                            Console.WriteLine("\nThe panther lunges at you, but you dodge the attack!");
                        }
                        else // Panther hits player.
                        {
                            tempDamage = pantherDamage;
                            Console.WriteLine($"\nThe panther attacks you and deals {tempDamage} damage!");
                            playerHealth -= tempDamage;
                            RefreshStats();
                        }
                        turnOrder = 1;
                        break;
                }
                Console.WriteLine("Press ENTER to continue...");
                do
                {
                    enter = Console.ReadKey(true);
                } while (enter.Key != ConsoleKey.Enter);
                InGameHeader();
                PantherHealth();
            }
            if (playerHealth <= 0) // Player loses combat condition.
            {
                playerHealth = 0;
                RefreshStats();
                Console.WriteLine("\n\nYou have been defeated by the panther...");
                Console.WriteLine("Press ENTER to return to Main Menu");
                do
                {
                    enter = Console.ReadKey(true);
                } while (enter.Key != ConsoleKey.Enter);
                GameOver();
                SceneChanges();

            }
            else if (panther <= 0) // Player wins combat condition.
            {
                PlayVictoryMusic();
                Console.WriteLine("\n\nYou have defeated the panther!");
                Console.WriteLine("You survive and can continue your adventure!");
                Console.Write("Press ENTER to continue");
                do
                {
                    enter = Console.ReadKey(true);
                } while (enter.Key != ConsoleKey.Enter);
                Loading();
                PlayGameMusic();
                gameState = 3; // Return to jungle after combat.
                combat = true;
            }
        }
         static void ClearAndKeepTitle() // Clear console but keep title at top
        {
            Console.Clear();
            Console.SetCursorPosition(0, 0);
            Console.WriteLine(_title);
            Console.SetCursorPosition(0, _contentStartLine);
        }

        static void InGameHeader()  // Clear Console and add header w/ title and tlayer health.
        {
            Console.Clear();
            Console.SetCursorPosition(0, 0);
            Console.WriteLine(_title);
            Inventory();
            PlayerHealth();
            Console.SetCursorPosition(0, 6);
        }
        static void RefreshStats() // Refresh 1 line inventory items and player health.
        {
            var cursorPos = Console.GetCursorPosition();
            Console.SetCursorPosition(0, 3);
            Inventory();
            PlayerHealth();
            Console.SetCursorPosition(cursorPos.Left, cursorPos.Top);
        }
        static void ExitGame() // Game exit method.
        {
            Console.Write("EXITING GAME");
            Loading();
            Console.WriteLine("Thanks for playing!");
            StopBackgroundMusic(); // Stop music before exiting
            Environment.Exit(0);
        }
        static void Inventory() // Array populating items w/ 3 item limit.
        {
            Console.Write($"Inventory Items ({itemCount}): ");
            for (int i = 0; i < inventory.Length; i++)
            {
                if (inventory[i] != null)
                    Console.Write($"{i+1}. {inventory[i]} | ");
                else if (itemCount == 0)
                {
                    Console.Write("No items... ");
                    break;
                }
            }
        }
        static void PlayerHealth() // Player health method w/ health bar animation. 
        {
            if (playerHealth < 0)
            {
                playerHealth = 0;
            }
            double healthBar = playerHealth/10; 
            Console.Write($"Hit Points: {playerHealth} [");
            for (double i = 0; i < 10; i++) // For loop creation of health bar by hit points/10.
            {
                if (i < healthBar)
                {
                    Console.Write("+");
                }
                else
                {
                    Console.Write("_");
                }
            }
            Console.Write("]                     \n"); // Extra spaces to clear line.
            Console.WriteLine("----------------------------------------------------------------------"); // Extra line for separation.
        }
                static void PantherHealth() // Enemy Panther hit points and health bar animation.
        {
            if (panther < 0)
            {
                panther = 0;
            }
            double healthBar = panther/5; 
            Console.Write($"ENEMY: Panther Hit Points: {panther} [");
            for (double i = 0; i < 10; i++) // For loop creation of health bar by hit points/5.
            {
                if (i < healthBar)
                {
                    Console.Write("+");
                }
                else
                {
                    Console.Write("_");
                }
            }
            Console.Write("]                     \n"); // Extra spaces to clear line.
            Console.WriteLine("----------------------------------------------------------------------"); // Extra line for separation.
        }
        static void GameOver()
        {
            PlayGameOverMusic();
            InGameHeader();
            Console.WriteLine("\n\n---GAME OVER---");
            Console.WriteLine($"{charName} has perished on the island...");
            Console.WriteLine("You have lost all your health points.");
            Console.WriteLine("Better luck next time!");
            // Reset ALL game variables
            panther = 50;
            playerHealth = 100;
            selectInput = 0;
            charName = "";
            // Reset all boolean flags
            combat = false;
            hasKey = false;
            hasTorch = false;
            treasureFound = false;
            hasSword = false;
            hasPotion = false;
            stickBroken = false;
            villageFound = false;
            victory = false;
            // Reset inventory
            Array.Clear(inventory, 0, inventory.Length);
            itemCount = 0;
            // Reset ALL scene counters
            gameState = 0;
            shoreCount = 0;
            jungleCount = 0;
            deepJungleCount = 0;  
            shipwreckCount = 0;
            villageCount = 0;      
            Console.Write("\nPress ENTER to return to Main Menu");
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
            } while (key.Key != ConsoleKey.Enter);
            Loading();
            gameState = 9;
            PlayMenuMusic();  // Switch back to menu music
            SceneChanges();
        }
        static void Victory() // Victory function to congratulate player, reset variables and return to main menu.
        {
            PlayVictoryMusic();
            InGameHeader();
            Console.WriteLine("\n\n---VICTORY!---");
            Console.WriteLine($"Congratulations {charName}!");
            Console.WriteLine("You have successfully completed your adventure.");
            
            Console.WriteLine("Thank you for playing!");
            Console.WriteLine("\n\nCredits:");
            Console.WriteLine("Game Design: Ryan Spencer");
            Console.WriteLine("Programming: Ryan Spencer");
            Console.WriteLine("Sound: Ryan Spencer");
            Console.WriteLine("Story Concept: Yousef Elarian");
            Console.Write("\nPress ENTER to return to Main Menu");
            ConsoleKeyInfo enter;
            do
            {
                enter = Console.ReadKey(true);
            } while (enter.Key != ConsoleKey.Enter);
            // Reset ALL variables
            playerHealth = 100;
            panther = 50;
            selectInput = 0;
            charName = "";
            // Reset all boolean flags
            combat = false;
            hasKey = false;
            hasTorch = false;
            treasureFound = false;
            hasSword = false;
            hasPotion = false;
            stickBroken = false;
            villageFound = false;
            victory = false;
            
            // Reset inventory
            Array.Clear(inventory, 0, inventory.Length);
            itemCount = 0;
            
            // Reset ALL scene counters
            gameState = 0;
            shoreCount = 0;
            jungleCount = 0;
            deepJungleCount = 0;
            shipwreckCount = 0;
            villageCount = 0;
            
            Loading();
            gameState = 9;
            PlayMenuMusic();
            SceneChanges();
        }
        static void Main(string[] args) // Main game loop.
        {
            StartBackgroundMusic();
            ClearAndKeepTitle();
            gameState = 9;
            do
            {
                try
                {  
                    while (gameState != 8 && selectInput != 5) // Main game loop, continues until player exits from main menu. 
                    {
                        SceneChanges();
                    }
                }
                catch (Exception e) // Main exception catch to prevent crashes.
                {
                    Console.WriteLine($"Error: {e}");
                    Console.Write("Returning to Main Menu");
                    Loading();
                }
            } while (selectInput != 5);
            StopBackgroundMusic(); // Clean up audio resources.
        }
    }
}


