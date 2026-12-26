using Backend.Models;
using Microsoft.AspNetCore.Identity;

namespace Backend.Data;

// fills the database with made-up users and adoption listings for testing, which Program.cs only calls in development
public static class DbSeeder
{
    // every seeded user logs in with this password
    private const string Password = "password";

    // one listing is made for each row, and the photos sit next to the breed so that they always match, with the first one being shown on the card
    private record Pet(Species Species, string? OtherSpecies, string? Breed, params string[] PhotoUrls);

    private static readonly Pet[] Pets =
    [
        new(Species.Dog, null, "German Shepherd", "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/d0/German_Shepherd_-_DSC_0346_%2810096362833%29.jpg/500px-German_Shepherd_-_DSC_0346_%2810096362833%29.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/61/20110425_German_Shepherd_Dog_8505.jpg/500px-20110425_German_Shepherd_Dog_8505.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/15/German_shepherd_enjoying_the_sun.jpg/500px-German_shepherd_enjoying_the_sun.jpg"),
        new(Species.Dog, null, "Golden Retriever", "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/bd/Golden_Retriever_Dukedestiny01_drvd.jpg/500px-Golden_Retriever_Dukedestiny01_drvd.jpg"),
        new(Species.Dog, null, "Beagle", "https://thumb.wikimedia.org/wikipedia/commons/thumb/5/55/Beagle_600.jpg/500px-Beagle_600.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/34/Beagle_Dog_female.jpg/500px-Beagle_Dog_female.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/23/A_Beagle_sitting_next_to_dog_food.jpg/500px-A_Beagle_sitting_next_to_dog_food.jpg"),
        new(Species.Dog, null, "Pug", "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f3/Mops-duke-mopszucht-vom-maegdebrunnen.jpg/500px-Mops-duke-mopszucht-vom-maegdebrunnen.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/85/Pug_fawn.jpg/500px-Pug_fawn.jpg"),
        new(Species.Dog, null, "Siberian Husky", "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/8b/Husky_L.jpg/500px-Husky_L.jpg"),
        new(Species.Dog, null, "Dachshund", "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/be/%EB%8B%A5%EC%8A%A4%ED%9B%88%ED%8A%B8%28%EB%8B%A8%EB%AA%A8%EC%A2%85%29_%28Dachshund_%28Short%29%29.jpg/500px-%EB%8B%A5%EC%8A%A4%ED%9B%88%ED%8A%B8%28%EB%8B%A8%EB%AA%A8%EC%A2%85%29_%28Dachshund_%28Short%29%29.jpg"),
        new(Species.Dog, null, "Border Collie", "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e4/Border_Collie_600.jpg/500px-Border_Collie_600.jpg"),
        new(Species.Dog, null, "Poodle", "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f8/Full_attention_%288067543690%29.jpg/500px-Full_attention_%288067543690%29.jpg"),
        new(Species.Dog, null, "Shiba Inu", "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/6b/Taka_Shiba.jpg/500px-Taka_Shiba.jpg"),
        new(Species.Dog, null, "Chihuahua", "https://upload.wikimedia.org/wikipedia/commons/4/4c/Chihuahua1_bvdb.jpg"),
        new(Species.Dog, null, "Dalmatian", "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/68/Sun_Dog_Dalmatian.jpg/500px-Sun_Dog_Dalmatian.jpg"),
        new(Species.Dog, null, "Pembroke Welsh Corgi", "https://thumb.wikimedia.org/wikipedia/commons/thumb/9/99/Welsh_Pembroke_Corgi.jpg/500px-Welsh_Pembroke_Corgi.jpg"),
        new(Species.Cat, null, "Siamese", "https://upload.wikimedia.org/wikipedia/commons/1/16/Siamese_cat_Vaillante.JPG"),
        new(Species.Cat, null, "Persian", "https://upload.wikimedia.org/wikipedia/commons/8/81/Persialainen.jpg"),
        new(Species.Cat, null, "Maine Coon", "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/87/M%C3%A2le_Black_Silver_Blotched_Tabby.jpeg/500px-M%C3%A2le_Black_Silver_Blotched_Tabby.jpeg"),
        new(Species.Cat, null, "Bengal", "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/ba/Paintedcats_Red_Star_standing.jpg/500px-Paintedcats_Red_Star_standing.jpg"),
        new(Species.Cat, null, "Ragdoll", "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/64/Ragdoll_from_Gatil_Ragbelas.jpg/500px-Ragdoll_from_Gatil_Ragbelas.jpg"),
        new(Species.Cat, null, "British Shorthair", "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/2d/Mystica_from_British_Empire_Cattery.jpg/500px-Mystica_from_British_Empire_Cattery.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1c/Blue_shorthair_british_cat.jpg/500px-Blue_shorthair_british_cat.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/4b/British_Shorthair_Cat_2.jpg/500px-British_Shorthair_Cat_2.jpg"),
        new(Species.Cat, null, "Russian Blue", "https://upload.wikimedia.org/wikipedia/commons/4/4f/Russian_blue_kitten_%28cropped%29.jpg"),
        new(Species.Cat, null, "Scottish Fold", "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/ba/Scottish_Fold_-_CFF_cat_show_Heinola_2008-05-03_IMG_7882.JPG/500px-Scottish_Fold_-_CFF_cat_show_Heinola_2008-05-03_IMG_7882.JPG"),
        new(Species.Cat, null, "Abyssinian", "https://thumb.wikimedia.org/wikipedia/commons/thumb/9/9b/Gustav_chocolate.jpg/500px-Gustav_chocolate.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/5/57/Abyssinian_cat_-_Patricia.jpg/500px-Abyssinian_cat_-_Patricia.jpg"),
        new(Species.Cat, null, "Tabby", "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/4d/Cat_November_2010-1a.jpg/500px-Cat_November_2010-1a.jpg"),
        new(Species.Bird, null, "Budgerigar", "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/4a/Budgerigar-male-strzelecki-qld.jpg/500px-Budgerigar-male-strzelecki-qld.jpg",
            "https://upload.wikimedia.org/wikipedia/commons/8/89/Adul_male_green_Budgerigar_with_carrot_on_face.jpg"),
        new(Species.Bird, null, "Cockatiel", "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/8a/Cockatiel_3.jpg/500px-Cockatiel_3.jpg"),
        new(Species.Bird, null, "Sun Conure", "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/24/Aratinga_solstitialis_-_Loro_Parque_01.jpg/500px-Aratinga_solstitialis_-_Loro_Parque_01.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/a6/Sun_conures_in_Gyeongju_Bird_Park_%281%29.jpg/500px-Sun_conures_in_Gyeongju_Bird_Park_%281%29.jpg"),
        new(Species.Bird, null, "Rosy-faced Lovebird", "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/bf/Rosy-faced_lovebird_%28Agapornis_roseicollis_roseicollis%29_2.jpg/500px-Rosy-faced_lovebird_%28Agapornis_roseicollis_roseicollis%29_2.jpg"),
        new(Species.Bird, null, "Canary", "https://thumb.wikimedia.org/wikipedia/commons/thumb/c/ce/GelbA.JPG/500px-GelbA.JPG"),
        new(Species.Bird, null, "African Grey Parrot", "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/3c/Perroquet_%C3%A0_Yampopo_Beach_-_Douala.jpg/500px-Perroquet_%C3%A0_Yampopo_Beach_-_Douala.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/28/African_grey_parrot_%28psttacus_erithacus%29.jpg/500px-African_grey_parrot_%28psttacus_erithacus%29.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/ba/Psittacus_erithacus_qtl1.jpg/500px-Psittacus_erithacus_qtl1.jpg"),
        new(Species.Rabbit, null, "Holland Lop", "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/66/Holland_Lop_Bunny_Standing_On_Her_Back_Feet.jpg/500px-Holland_Lop_Bunny_Standing_On_Her_Back_Feet.jpg"),
        new(Species.Rabbit, null, "Holland Lop", "https://thumb.wikimedia.org/wikipedia/commons/thumb/5/53/Grey_Holland_Lop_rabbit.jpg/500px-Grey_Holland_Lop_rabbit.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/b3/A_grey_holland_lop_rabbit.jpg/500px-A_grey_holland_lop_rabbit.jpg"),
        new(Species.Rabbit, null, "Netherland Dwarf", "https://thumb.wikimedia.org/wikipedia/commons/thumb/5/5f/Rabbit-with-grass.jpg/500px-Rabbit-with-grass.jpg"),
        new(Species.Rabbit, null, "Lionhead", "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/6d/Lionhead_rabbit_Dobby.jpg/500px-Lionhead_rabbit_Dobby.jpg"),
        new(Species.Rabbit, null, "Flemish Giant", "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/34/Lapin_geant_des_flandres.JPG/500px-Lapin_geant_des_flandres.JPG"),
        new(Species.Rabbit, null, "Dutch", "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/48/American_Grand_Champion_Dutch_Rabbit.jpg/500px-American_Grand_Champion_Dutch_Rabbit.jpg"),
        new(Species.Other, "Ferret", null, "https://upload.wikimedia.org/wikipedia/commons/2/2a/Mustela_putorius_furo.jpg"),
        new(Species.Other, "Ferret", null, "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f2/A_ferret.jpg/500px-A_ferret.jpg"),
        new(Species.Other, "Ferret", "Angora", "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/a9/Angora_Ferret_Ranko.JPG/500px-Angora_Ferret_Ranko.JPG"),
        new(Species.Other, "Ferret", null, "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f9/BLADE_FERRET.JPG/500px-BLADE_FERRET.JPG"),
        new(Species.Other, "Guinea Pig", null, "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/30/George_the_amazing_guinea_pig.jpg/500px-George_the_amazing_guinea_pig.jpg"),
        new(Species.Other, "Hamster", "Golden Hamster", "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/6b/Golden_hamster_front_1.jpg/500px-Golden_hamster_front_1.jpg"),
    ];

    // the first two are the easy ones to type when logging in
    private static readonly (string Email, string FirstName, string LastName)[] People =
    [
        ("test@email.com", "Alex", "Rivera"),
        ("123@email.com", "Sam", "Carter"),
        ("maya.patel@email.com", "Maya", "Patel"),
        ("liam.chen@email.com", "Liam", "Chen"),
        ("sofia.rossi@email.com", "Sofia", "Rossi"),
        ("noah.kim@email.com", "Noah", "Kim"),
        ("amina.yusuf@email.com", "Amina", "Yusuf"),
        ("lucas.meyer@email.com", "Lucas", "Meyer"),
        ("priya.das@email.com", "Priya", "Das"),
        ("emma.brooks@email.com", "Emma", "Brooks"),
    ];

    private static readonly (string City, string State, string Country)[] Places =
    [
        ("Austin", "Texas", "United States"),
        ("Portland", "Oregon", "United States"),
        ("Toronto", "Ontario", "Canada"),
        ("Melbourne", "Victoria", "Australia"),
        ("Dhaka", "Dhaka", "Bangladesh"),
    ];

    private static readonly string[] PetNames =
    [
        "Buddy", "Luna", "Milo", "Bella", "Charlie", "Coco", "Max", "Daisy", "Rocky", "Willow",
        "Oscar", "Nala", "Leo", "Ruby", "Simba", "Hazel", "Toby", "Pepper", "Finn", "Olive",
        "Ziggy", "Mango", "Kiwi", "Sunny", "Pip", "Clover", "Biscuit", "Mochi", "Peanut", "Ginger",
        "Shadow", "Poppy", "Jasper", "Maple", "Bandit", "Noodle", "Loki", "Honey", "Teddy", "Pixie",
    ];

    // {0} is replaced with the pet's name
    private static readonly string[] Descriptions =
    [
        "{0} is friendly, curious and gets along with everyone.",
        "{0} is a little shy at first but becomes very affectionate after a few days.",
        "{0} is playful, full of energy and loves attention.",
        "{0} is calm and gentle, and would suit a quiet home.",
        "We are moving and sadly can't take {0} with us, so we are looking for a loving family.",
    ];

    private static readonly string?[] ExtraInfos =
    [
        null, "Up to date on vaccinations.", "Nervous around loud noises.", "Used to living with children.", "Best as the only pet in the home.",
    ];

    public static void Seed(AppDbContext db)
    {
        // the first user existing means that the data was already added on an earlier run
        if (db.Users.Any(u => u.Email == People[0].Email)) return;

        // the fixed number makes the random picks come out the same on every machine, so the whole team sees the same data
        var random = new Random(470);

        var users = People.Select(person => MakeUser(person, random)).ToList();
        db.Users.AddRange(users);

        // both lists are shuffled so that the species are mixed on the page and every pet gets a different name
        var pets = Pets.ToArray();
        var names = PetNames.ToArray();
        random.Shuffle(pets);
        random.Shuffle(names);
        for (var i = 0; i < pets.Length; i++)
            db.Listings.Add(MakeListing(pets[i], names[i], Pick(users, random), random));

        db.SaveChanges();
    }

    private static User MakeUser((string Email, string FirstName, string LastName) person, Random random)
    {
        var place = Pick(Places, random);
        var animalTypes = new[] { "Dog", "Cat", "Bird", "Rabbit", "Ferret" };
        random.Shuffle(animalTypes);
        var numberOfAnimals = random.Next(4);   // 0 to 3, with each animal being a different type

        var user = new User
        {
            Email = person.Email,
            FirstName = person.FirstName,
            LastName = person.LastName,
            DateOfBirth = new DateOnly(random.Next(1965, 2005), random.Next(1, 13), random.Next(1, 29)),
            City = place.City,
            State = place.State,
            Country = place.Country,
            Address = $"{random.Next(1, 200)} Main Street",
            ProfilePictureUrl = $"https://api.dicebear.com/9.x/avataaars/svg?seed={person.FirstName}",   // a cartoon face made from the name
            NumberOfAnimals = numberOfAnimals,
            AnimalTypes = animalTypes.Take(numberOfAnimals).ToList(),
            Visibility = Pick(Enum.GetValues<ProfileVisibility>(), random),
            LookingToAdopt = random.Next(2) == 0,
            LookingToFoster = random.Next(2) == 0,
        };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, Password);
        return user;
    }

    private static AdoptionListing MakeListing(Pet pet, string name, User owner, Random random)
    {
        var ageGroup = Pick(Enum.GetValues<AgeGroup>(), random);
        return new AdoptionListing
        {
            Owner = owner,
            PetName = name,
            Species = pet.Species,
            OtherSpecies = pet.OtherSpecies,
            Breed = pet.Breed,
            Sex = Pick(Enum.GetValues<Sex>(), random),
            AgeGroup = ageGroup,
            Age = ageGroup switch
            {
                AgeGroup.Baby => $"{random.Next(2, 10)} months",
                AgeGroup.YoungAdult => $"1 year {random.Next(2, 12)} months",
                AgeGroup.Adult => $"{random.Next(3, 6)} years",
                _ => null,   // left empty for seniors, since the age is optional and often unknown
            },
            Description = string.Format(Pick(Descriptions, random), name),
            Diet = pet.Species switch
            {
                Species.Dog => "Dry dog food twice a day.",
                Species.Cat => "Wet cat food in the morning and dry food at night.",
                Species.Bird => "Seed mix with fresh fruit and vegetables.",
                Species.Rabbit => "Unlimited hay, leafy greens and a few pellets.",
                _ => $"{pet.OtherSpecies} food from the pet store and fresh water.",
            },
            PhotoUrls = pet.PhotoUrls.ToList(),
            ExtraInfo = Pick(ExtraInfos, random),
            CreatedAt = DateTime.UtcNow.AddMinutes(-random.Next(30 * 24 * 60)),   // some time in the last 30 days
        };
    }

    private static T Pick<T>(IList<T> options, Random random) => options[random.Next(options.Count)];
}
