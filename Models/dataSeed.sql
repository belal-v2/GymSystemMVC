Use GymSystem;
Go

Begin Transaction;

-- 1. Plans (3 Active + 1 Inactive to test both card states in Plan/Index)
Insert InTo Plans (Name, Description, DurationDays, Price, IsActive)
Values
    ('Monthly Basic',  'Full gym floor access and cardio area for 30 days.',                 30,  650.00,  1),
    ('Quarterly Pro',  'Gym access plus 2 group classes per week and InBody check.',         90,  1750.00, 1),
    ('Annual VIP',     'Unlimited gym, all group sessions, sauna, and monthly PT review.',   365, 5800.00, 1),
    ('Summer Promo',   'Legacy seasonal offer no longer open for new subscriptions.',        30,  450.00,  0);

-- 2. Members (Gender: 1 = Male, 2 = Female)
Insert InTo Members (Name, Email, Phone, DateOfBirth, Gender, Photo, Address_BuildingNumber, Address_Street, Address_City)
Values
    ('Belal Waheed',  'belal.waheed@gmail.com',  '01012345678', '2004-05-15', 1, Null, 14, 'Abbas El Akkad St',    'Cairo'),
    ('Ali Ramadan',   'ali.ramadan@gmail.com',   '01123456789', '2000-08-22', 1, Null, 28, 'Gameat El Dewal St',   'Giza'),
    ('Marem Omar',    'marem.omar@gmail.com',    '01234567890', '2005-03-10', 2, Null, 7,  '9th St, Maadi',        'Cairo'),
    ('Romesa 3essam', 'romesa.3essam@gmail.com', '01511223344', '2004-11-04', 2, Null, 52, 'El Horreya Rd',        'Alexandria');

-- 3. Trainers (Speciality: 1 = GeneralFitness, 2 = Yoga, 3 = Boxing, 4 = CrossFit)
Insert InTo Trainers (Name, Email, Phone, DateOfBirth, Gender, Speciality, Address_BuildingNumber, Address_Street, Address_City)
Values
    ('Omar Feras',     'omar.feras@routegym.eg',     '01098765432', '2000-02-14', 1, 1, 19, 'Makram Ebeid St',  'Cairo'),
    ('3mr Ali',        '3mr.ali@routegym.eg',        '01187654321', '1965-09-03', 1, 3, 41, 'El Tahrir St',     'Giza'),
    ('Bola Waheed',    'bola.waheed@routegym.eg',    '01276543210', '2000-06-19', 1, 4, 11, 'Smouha Main St',   'Alexandria'),
    ('3essam Ramadan', '3essam.ramadan@routegym.eg', '01599887766', '1965-12-01', 1, 2, 5,  'El Gomhoria St',   'Mansoura');

-- Look up actual generated IDs
Declare @TrainerOmar   int = (Select Top 1 Id From Trainers Where Email = 'omar.feras@routegym.eg');
Declare @Trainer3mr    int = (Select Top 1 Id From Trainers Where Email = '3mr.ali@routegym.eg');
Declare @TrainerBola   int = (Select Top 1 Id From Trainers Where Email = 'bola.waheed@routegym.eg');
Declare @Trainer3essam int = (Select Top 1 Id From Trainers Where Email = '3essam.ramadan@routegym.eg');

Declare @MemberBelal   int = (Select Top 1 Id From Members Where Email = 'belal.waheed@gmail.com');
Declare @MemberAli     int = (Select Top 1 Id From Members Where Email = 'ali.ramadan@gmail.com');
Declare @MemberMarem   int = (Select Top 1 Id From Members Where Email = 'marem.omar@gmail.com');
Declare @MemberRomesa  int = (Select Top 1 Id From Members Where Email = 'romesa.3essam@gmail.com');

Declare @PlanMonthly   int = (Select Top 1 Id From Plans Where Name = 'Monthly Basic');
Declare @PlanQuarterly int = (Select Top 1 Id From Plans Where Name = 'Quarterly Pro');
Declare @PlanAnnual    int = (Select Top 1 Id From Plans Where Name = 'Annual VIP');

-- 4. Sessions (Capacity 1-25, EndDate > StartDate)
Insert InTo Sessions (Description, Capacity, StartDate, EndDate, TrainerId)
Values
    ('Morning Full-Body Conditioning', 18, DateAdd(Hour, 2,  DateAdd(Day, 1, GetDate())), DateAdd(Hour, 3,  DateAdd(Day, 1, GetDate())), @TrainerOmar),
    ('Evening Boxing Fundamentals',    12, DateAdd(Hour, 6,  DateAdd(Day, 2, GetDate())), DateAdd(Hour, 7,  DateAdd(Day, 2, GetDate())), @Trainer3mr),
    ('CrossFit WOD & Strength',        15, DateAdd(Hour, 4,  DateAdd(Day, 3, GetDate())), DateAdd(Hour, 5,  DateAdd(Day, 3, GetDate())), @TrainerBola),
    ('Sunset Mobility & Yoga',         20, DateAdd(Hour, 5,  DateAdd(Day, 4, GetDate())), DateAdd(Hour, 6,  DateAdd(Day, 4, GetDate())), @Trainer3essam);

-- 5. MemberShips (3 Active + 1 Expired, max 1 active per member)
Insert InTo MemberShips (MemberId, PlanId, StartDate, EndDate)
Values
    (@MemberBelal,  @PlanQuarterly, GetDate(),                    DateAdd(Day, 90,  GetDate())),
    (@MemberAli,    @PlanMonthly,   GetDate(),                    DateAdd(Day, 30,  GetDate())),
    (@MemberMarem,  @PlanAnnual,    DateAdd(Day, -10, GetDate()), DateAdd(Day, 355, GetDate())),
    (@MemberRomesa, @PlanMonthly,   DateAdd(Day, -45, GetDate()), DateAdd(Day, -15, GetDate()));

Commit Transaction;
Go