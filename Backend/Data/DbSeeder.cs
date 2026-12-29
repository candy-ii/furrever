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
        new(Species.Dog, null, "Shiba Inu", "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/6b/Taka_Shiba.jpg/500px-Taka_Shiba.jpg",
            "https://upload.wikimedia.org/wikipedia/commons/f/fe/Shiba_Inu_Dog_Portrait_%28cc%29_%284115686100%29.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/c/c5/2011-04-02_a_Shiba_Inu_in_Japan.jpg/500px-2011-04-02_a_Shiba_Inu_in_Japan.jpg"),
        new(Species.Dog, null, "Chihuahua", "https://upload.wikimedia.org/wikipedia/commons/4/4c/Chihuahua1_bvdb.jpg"),
        new(Species.Dog, null, "Dalmatian", "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/68/Sun_Dog_Dalmatian.jpg/500px-Sun_Dog_Dalmatian.jpg"),
        new(Species.Dog, null, "Pembroke Welsh Corgi", "https://thumb.wikimedia.org/wikipedia/commons/thumb/9/99/Welsh_Pembroke_Corgi.jpg/500px-Welsh_Pembroke_Corgi.jpg"),
        new(Species.Cat, null, "Siamese", "https://upload.wikimedia.org/wikipedia/commons/1/16/Siamese_cat_Vaillante.JPG"),
        new(Species.Cat, null, "Persian", "https://upload.wikimedia.org/wikipedia/commons/8/81/Persialainen.jpg"),
        new(Species.Cat, null, "Maine Coon", "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/87/M%C3%A2le_Black_Silver_Blotched_Tabby.jpeg/500px-M%C3%A2le_Black_Silver_Blotched_Tabby.jpeg"),
        new(Species.Cat, null, "Bengal", "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/ba/Paintedcats_Red_Star_standing.jpg/500px-Paintedcats_Red_Star_standing.jpg"),
        new(Species.Cat, null, "Ragdoll", "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/64/Ragdoll_from_Gatil_Ragbelas.jpg/500px-Ragdoll_from_Gatil_Ragbelas.jpg",
            "https://upload.wikimedia.org/wikipedia/commons/7/71/Ragdoll_cat_Merlin_0733.jpg"),
        new(Species.Cat, null, "British Shorthair", "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/2d/Mystica_from_British_Empire_Cattery.jpg/500px-Mystica_from_British_Empire_Cattery.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1c/Blue_shorthair_british_cat.jpg/500px-Blue_shorthair_british_cat.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/4b/British_Shorthair_Cat_2.jpg/500px-British_Shorthair_Cat_2.jpg"),
        new(Species.Cat, null, "Russian Blue", "https://upload.wikimedia.org/wikipedia/commons/4/4f/Russian_blue_kitten_%28cropped%29.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/7/76/Male_Russian_Blue_cat_at_the_2011_Moscow_Cat_Show_%285624853840%29.jpg/500px-Male_Russian_Blue_cat_at_the_2011_Moscow_Cat_Show_%285624853840%29.jpg",
            "https://thumb.wikimedia.org/wikipedia/commons/thumb/7/72/Russian_Blue_Cat_American_type.jpg/500px-Russian_Blue_Cat_American_type.jpg"),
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

    // separate from Seed, so that existing databases also receive the admin account
    public static void SeedAdmin(AppDbContext db)
    {
        const string adminEmail = "admin@email.com";
        var existing = db.Users.FirstOrDefault(u => u.Email == adminEmail);
        if (existing != null)
        {
            if (!existing.IsAdmin)
            {
                existing.IsAdmin = true;
                db.SaveChanges();
            }
            return;
        }

        var hasher = new PasswordHasher<User>();
        var admin = new User
        {
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "User",
            DateOfBirth = new DateOnly(1995, 1, 1),
            City = "Dhaka",
            State = "Dhaka",
            Country = "Bangladesh",
            IsAdmin = true
        };
        admin.PasswordHash = hasher.HashPassword(admin, "1234");
        db.Users.Add(admin);
        db.SaveChanges();
    }

    // one made-up fundraiser per row, with its own photos so that it can't be mistaken for one of the listings, and where the
    // donations are from the user with that email, or from a guest when it is a name instead
    private static readonly (string Creator, string PetName, Species Species, string? OtherSpecies, string[] PhotoUrls,
        decimal Goal, int DaysAgo, string Description, (string Donor, decimal Amount, string? Comment)[] Donations)[] FundraiserRows =
    [
        ("maya.patel@email.com", "Biscuit", Species.Dog, null,
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/6/67/Beagle_013.jpg/500px-Beagle_013.jpg",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/9/95/Beagle_photographs_by_Rafael_Acorsi_04.jpg/500px-Beagle_photographs_by_Rafael_Acorsi_04.jpg"],
            500, 9, "Biscuit was hit by a car and needs surgery on his back leg.",
            [("test@email.com", 200, "Get well soon, Biscuit!"), ("123@email.com", 150, null), ("Rafi", 100, "From one beagle family to another.")]),
        ("liam.chen@email.com", "Olive", Species.Cat, null,
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/d/de/A_Siamese_cat_in_a_clinic.jpg/500px-A_Siamese_cat_in_a_clinic.jpg"],
            120, 7, "Olive needs dental treatment before she can eat dry food again.",
            [("sofia.rossi@email.com", 20, "Hope this helps a little.")]),
        ("sofia.rossi@email.com", "Kiwi", Species.Bird, null,
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/8/8e/Kiwi_budgerigar_Slovakia_2025.jpg/500px-Kiwi_budgerigar_Slovakia_2025.jpg"],
            40, 6, "A bigger cage, so that Kiwi finally has room to fly.",
            [("noah.kim@email.com", 15, null), ("emma.brooks@email.com", 25, "Fly high!")]),
        ("noah.kim@email.com", "Clover", Species.Rabbit, null,
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/6/61/Holland_lop_bunny.JPG/500px-Holland_lop_bunny.JPG"],
            200, 5, "Clover has an ear infection and needs medicine for two months.",
            [("maya.patel@email.com", 90, null), ("Nadia", 100, "Poor little ears.")]),
        ("amina.yusuf@email.com", "Bandit", Species.Other, "Ferret",
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/6/6a/Pet_ferret_-_geograph.org.uk_-_8007550.jpg/500px-Pet_ferret_-_geograph.org.uk_-_8007550.jpg"],
            80, 4, "Vaccinations and a check-up for Bandit, who was found on the street.", []),
        ("lucas.meyer@email.com", "Max", Species.Dog, null,
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/8/85/2.5-year-old_fawn_male_pug.jpg/500px-2.5-year-old_fawn_male_pug.jpg"],
            1000, 3, "Max can hardly breathe and needs an operation on his airways.",
            [("priya.das@email.com", 250, "My pug had the same operation and is doing great now.")]),
        ("priya.das@email.com", "Nala", Species.Cat, null,
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/d/dd/Maine_Coon_%2812835%29.jpg/500px-Maine_Coon_%2812835%29.jpg"],
            300, 2, "Nala needs special food for her kidneys for the rest of the year.", []),
        ("emma.brooks@email.com", "Peanut", Species.Other, "Hamster",
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/b/bd/Cheeks.JPG/500px-Cheeks.JPG"],
            25, 1, "A new wheel and some bedding for Peanut.",
            [("liam.chen@email.com", 5, "Run, Peanut, run!")]),
    ];

    // separate from Seed, so that databases which already have the other test data get the fundraisers too
    public static void SeedFundraisers(AppDbContext db)
    {
        var emails = People.Select(p => p.Email).ToList();
        var users = db.Users.Where(u => emails.Contains(u.Email)).ToDictionary(u => u.Email);
        if (users.Count < People.Length) return;   // some of the test users were deleted

        // one of these users having a fundraiser means that they were already added on an earlier run
        var creatorIds = FundraiserRows.Select(row => users[row.Creator].Id).ToList();
        if (db.Fundraisers.Any(f => creatorIds.Contains(f.CreatorId))) return;

        foreach (var row in FundraiserRows)
        {
            var creator = users[row.Creator];
            var createdAt = DateTime.UtcNow.AddDays(-row.DaysAgo);

            db.Fundraisers.Add(new Fundraiser
            {
                CreatorId = creator.Id,
                CreatorFirstName = creator.FirstName,
                CreatorLastName = creator.LastName,
                PetName = row.PetName,
                Species = row.Species,
                OtherSpecies = row.OtherSpecies,
                GoalAmount = row.Goal,
                Description = row.Description,
                PhotoUrls = row.PhotoUrls.ToList(),
                CreatedAt = createdAt,
                Status = FundraiserStatus.Approved,
                Donations = row.Donations.Select((d, i) =>
                {
                    var donor = users.GetValueOrDefault(d.Donor);   // null for guests
                    return new Donation
                    {
                        DonorId = donor?.Id.ToString() ?? "guest",
                        DonorFirstName = donor?.FirstName ?? d.Donor,
                        DonorLastName = donor?.LastName ?? "Ahmed",
                        Amount = d.Amount,
                        Comment = d.Comment,
                        CreatedAt = createdAt.AddHours(i + 1),
                    };
                }).ToList(),
            });
        }
        db.SaveChanges();
    }

    // one made-up lost and found post per row, where the location is the creator's own
    private static readonly (string Creator, string PetName, string[] PhotoUrls, int DaysAgo, LostFoundStatus Status,
        string Description)[] LostFoundRows =
    [
        ("liam.chen@email.com", "Smokey",
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/6/65/Blue_Eyes_%2827408857786%29.jpg/500px-Blue_Eyes_%2827408857786%29.jpg"],
            1, LostFoundStatus.Missing, "Smokey slipped out of the front door in the evening. She has bright blue eyes and is very shy."),
        ("sofia.rossi@email.com", "Caramel",
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e1/Holland_lop_rabbit.jpg/500px-Holland_lop_rabbit.jpg"],
            2, LostFoundStatus.Missing, "Caramel dug a hole under the garden fence. He comes to anyone with a carrot."),
        ("amina.yusuf@email.com", "Casper",
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f1/Albino_Ferret.JPG/500px-Albino_Ferret.JPG",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/68/Albino_ferret.jpg/500px-Albino_ferret.jpg"],
            3, LostFoundStatus.Missing, "Casper opened his cage by himself again. He likes to hide in small, dark places."),
        ("noah.kim@email.com", "Ash",
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/2/2c/Maine_coon_ung_hane_svart_smoke.jpg/500px-Maine_coon_ung_hane_svart_smoke.jpg",
                "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/61/Black_Smoke_maine_Coon.jpg/500px-Black_Smoke_maine_Coon.jpg"],
            4, LostFoundStatus.Missing, "Ash didn't come home after his morning walk. He is large, grey and very fluffy."),
        ("lucas.meyer@email.com", "Waffles",
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/0/02/A_dog_wrapped_up_into_a_blanket.jpg/500px-A_dog_wrapped_up_into_a_blanket.jpg"],
            5, LostFoundStatus.Found, "Waffles ran off in the park, still wearing his blanket."),
        ("emma.brooks@email.com", "Lemon",
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/4/43/Budgerigar_yellow.jpg/500px-Budgerigar_yellow.jpg"],
            6, LostFoundStatus.Found, "Lemon flew out of the kitchen window. She is bright yellow and whistles a lot."),
        ("priya.das@email.com", "Truffle",
            ["https://thumb.wikimedia.org/wikipedia/commons/thumb/3/3b/Dove_Longhaired_Syrian_Hamster.jpg/500px-Dove_Longhaired_Syrian_Hamster.jpg"],
            7, LostFoundStatus.Missing, "Truffle escaped while we were moving house. She is tiny, grey and fast."),
    ];

    // separate from Seed for the same reason as SeedFundraisers
    public static void SeedLostFound(AppDbContext db)
    {
        var emails = LostFoundRows.Select(row => row.Creator).ToList();
        var users = db.Users.Where(u => emails.Contains(u.Email)).ToDictionary(u => u.Email);
        if (users.Count < emails.Count) return;   // some of the test users were deleted

        // one of these users having a post means that they were already added on an earlier run
        var creatorIds = users.Values.Select(u => u.Id).ToList();
        if (db.LostFoundPosts.Any(p => creatorIds.Contains(p.CreatorId))) return;

        foreach (var row in LostFoundRows)
        {
            var creator = users[row.Creator];
            var createdAt = DateTime.UtcNow.AddDays(-row.DaysAgo);
            db.LostFoundPosts.Add(new LostFoundPost
            {
                CreatorId = creator.Id,
                PetName = row.PetName,
                Description = row.Description,
                PhotoUrls = row.PhotoUrls.ToList(),
                City = creator.City,
                State = creator.State,
                Country = creator.Country,
                Status = row.Status,
                LastSeen = DateOnly.FromDateTime(createdAt),
                CreatedAt = createdAt,
            });
        }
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
        };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, Password);
        return user;
    }

    private static Listing MakeListing(Pet pet, string name, User owner, Random random)
    {
        var ageGroup = Pick(Enum.GetValues<AgeGroup>(), random);
        return new Listing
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
