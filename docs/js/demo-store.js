﻿// VIP Gym Static Demo Store (localStorage-backed offline CRUD + role auth)
(function (global) {
  const STORE_KEY = "vip_demo_store_v1";
  const SESSION_KEY = "vip_demo_session_v1";

  const isoDate = (offsetDays = 0) => {
    const d = new Date();
    d.setDate(d.getDate() + offsetDays);
    return d.toISOString().slice(0, 10);
  };

  const isoNow = (offsetMinutes = 0) => {
    const d = new Date(Date.now() + offsetMinutes * 60000);
    return d.toISOString();
  };

  function createSeedData() {
    return {
      accounts: [
        {
          id: "u-admin",
          fullName: "VIP Admin",
          email: "admin@vipgym.com",
          password: "Admin@123",
          role: "GymManager",
        },
        {
          id: "u-staff",
          fullName: "Salma Nabil",
          email: "reception@vipgym.com",
          password: "Staff@123",
          role: "Receptionist",
        },
        {
          id: "u-trainer",
          fullName: "Karim Hassan",
          email: "trainer@vipgym.com",
          password: "Trainer@123",
          role: "Trainer",
          trainerId: "tr-1",
        },
        {
          id: "u-member",
          fullName: "Ahmed Tarek",
          email: "member@vipgym.com",
          password: "Member@123",
          role: "Member",
          memberId: "m-1",
        },
      ],
      employees: [
        {
          id: "emp-1",
          fullName: "Karim Hassan",
          phone: "01010001001",
          jobTitle: "Head Coach",
          baseSalary: 9500,
          isActive: true,
        },
        {
          id: "emp-2",
          fullName: "Omar Adel",
          phone: "01010001002",
          jobTitle: "Strength Trainer",
          baseSalary: 7500,
          isActive: true,
        },
        {
          id: "emp-3",
          fullName: "Salma Nabil",
          phone: "01010001003",
          jobTitle: "Receptionist",
          baseSalary: 5500,
          isActive: true,
        },
      ],
      trainers: [
        {
          id: "tr-1",
          fullName: "Karim Hassan",
          phone: "01010001001",
          email: "trainer@vipgym.com",
          maxMembersCapacity: 10,
          isActive: true,
        },
        {
          id: "tr-2",
          fullName: "Omar Adel",
          phone: "01010001002",
          email: "omar@vipgym.com",
          maxMembersCapacity: 10,
          isActive: true,
        },
        {
          id: "tr-3",
          fullName: "Tarek Fouad",
          phone: "01010001003",
          email: "tarek@vipgym.com",
          maxMembersCapacity: 8,
          isActive: true,
        },
      ],
      plans: [
        {
          id: "pl-1",
          name: "1 Month Starter",
          description: "Full gym access for 30 days with personal barcode.",
          type: "TimeBased",
          price: 650,
          durationInDays: 30,
          totalSessions: null,
          isActive: true,
        },
        {
          id: "pl-2",
          name: "3 Months Transformation",
          description:
            "90-day package with general workout plan and free InBody.",
          type: "TimeBased",
          price: 1750,
          durationInDays: 90,
          totalSessions: null,
          isActive: true,
        },
        {
          id: "pl-3",
          name: "12 Sessions Flex",
          description: "12 training sessions valid within 45 days.",
          type: "Both",
          price: 550,
          durationInDays: 45,
          totalSessions: 12,
          isActive: true,
        },
        {
          id: "pl-4",
          name: "12 Months VIP Annual",
          description:
            "Full year unlimited access + InBody + general coaching.",
          type: "TimeBased",
          price: 5800,
          durationInDays: 365,
          totalSessions: null,
          isActive: true,
        },
      ],
      members: [
        {
          id: "m-1",
          fullName: "Ahmed Tarek",
          phone: "01020002001",
          email: "member@vipgym.com",
          birthDate: "1997-05-14",
          gender: "Male",
          address: "Nasr City, Cairo",
          barcode: "VIP-1001",
          isActive: true,
          createdAt: isoNow(-43200),
        },
        {
          id: "m-2",
          fullName: "Nourhan Mostafa",
          phone: "01020002002",
          email: "nourhan.m@example.com",
          birthDate: "1999-09-22",
          gender: "Female",
          address: "Maadi, Cairo",
          barcode: "VIP-1002",
          isActive: true,
          createdAt: isoNow(-40000),
        },
        {
          id: "m-3",
          fullName: "Youssef Samir",
          phone: "01020002003",
          email: "youssef.s@example.com",
          birthDate: "1994-11-03",
          gender: "Male",
          address: "Heliopolis, Cairo",
          barcode: "VIP-1003",
          isActive: true,
          createdAt: isoNow(-32000),
        },
        {
          id: "m-4",
          fullName: "Mariam Khaled",
          phone: "01020002004",
          email: "mariam.k@example.com",
          birthDate: "2001-02-18",
          gender: "Female",
          address: "Dokki, Giza",
          barcode: "VIP-1004",
          isActive: false,
          createdAt: isoNow(-25000),
        },
        {
          id: "m-5",
          fullName: "Hossam El-Din",
          phone: "01020002005",
          email: "hossam.d@example.com",
          birthDate: "1993-08-12",
          gender: "Male",
          address: "Zamalek, Cairo",
          barcode: "VIP-1005",
          isActive: true,
          createdAt: isoNow(-15000),
        },
        {
          id: "m-6",
          fullName: "Laila Ashraf",
          phone: "01020002006",
          email: "laila.a@example.com",
          birthDate: "1998-03-27",
          gender: "Female",
          address: "New Cairo",
          barcode: "VIP-1006",
          isActive: true,
          createdAt: isoNow(-5000),
        },
      ],
      subscriptions: [
        {
          id: "sub-1",
          memberId: "m-1",
          planId: "pl-2",
          startDate: isoDate(-15),
          endDate: isoDate(75),
          totalSessions: null,
          remainingSessions: null,
          status: "Active",
          freezeCount: 0,
          discount: 0,
        },
        {
          id: "sub-2",
          memberId: "m-2",
          planId: "pl-1",
          startDate: isoDate(-28),
          endDate: isoDate(2),
          totalSessions: null,
          remainingSessions: null,
          status: "Active",
          freezeCount: 0,
          discount: 0,
        },
        {
          id: "sub-3",
          memberId: "m-3",
          planId: "pl-3",
          startDate: isoDate(-10),
          endDate: isoDate(35),
          totalSessions: 12,
          remainingSessions: 8,
          status: "Active",
          freezeCount: 0,
          discount: 0,
        },
        {
          id: "sub-4",
          memberId: "m-5",
          planId: "pl-4",
          startDate: isoDate(-30),
          endDate: isoDate(335),
          totalSessions: null,
          remainingSessions: null,
          status: "Active",
          freezeCount: 0,
          discount: 200,
        },
        {
          id: "sub-5",
          memberId: "m-6",
          planId: "pl-1",
          startDate: isoDate(-29),
          endDate: isoDate(1),
          totalSessions: null,
          remainingSessions: null,
          status: "Active",
          freezeCount: 1,
          discount: 0,
        },
      ],
      trainerAssignments: [
        {
          id: "ta-1",
          memberId: "m-1",
          trainerId: "tr-1",
          assignedAt: isoDate(-15),
          isActive: true,
        },
        {
          id: "ta-2",
          memberId: "m-2",
          trainerId: "tr-2",
          assignedAt: isoDate(-20),
          isActive: true,
        },
        {
          id: "ta-3",
          memberId: "m-3",
          trainerId: "tr-1",
          assignedAt: isoDate(-10),
          isActive: true,
        },
        {
          id: "ta-4",
          memberId: "m-5",
          trainerId: "tr-1",
          assignedAt: isoDate(-30),
          isActive: true,
        },
      ],
      trainerNotes: [
        {
          id: "tn-1",
          memberId: "m-1",
          trainerId: "tr-1",
          content:
            "Upper body hypertrophy split: increase bench press +2.5kg next session.",
          createdAt: isoNow(-1440),
        },
        {
          id: "tn-2",
          memberId: "m-3",
          trainerId: "tr-1",
          content:
            "Keep overhead movements light until shoulder mobility improves.",
          createdAt: isoNow(-720),
        },
      ],
      attendance: [
        {
          id: "att-1",
          memberId: "m-1",
          attendanceDate: isoDate(0),
          checkInTime: isoNow(-95),
          checkOutTime: null,
          notes: "Barcode scan",
        },
        {
          id: "att-2",
          memberId: "m-2",
          attendanceDate: isoDate(0),
          checkInTime: isoNow(-40),
          checkOutTime: null,
          notes: "Barcode scan",
        },
        {
          id: "att-3",
          memberId: "m-3",
          attendanceDate: isoDate(0),
          checkInTime: isoNow(-240),
          checkOutTime: isoNow(-150),
          notes: "Morning session",
        },
        {
          id: "att-4",
          memberId: "m-5",
          attendanceDate: isoDate(-1),
          checkInTime: isoNow(-1800),
          checkOutTime: null,
          notes: "Forgot to checkout",
        },
      ],
      deskRequests: [
        {
          id: "req-1",
          type: "FreezeSubscription",
          status: "Pending",
          memberId: "m-2",
          subscriptionId: "sub-2",
          freezeDays: 7,
          discountAmount: null,
          reason: "Travel",
          requestedByName: "Nourhan Mostafa",
          requestedByRole: "Member",
          createdAt: isoNow(-300),
          resolvedByName: null,
          resolvedAt: null,
          resolutionNote: null,
        },
      ],
      injuries: [
        {
          id: "inj-1",
          memberId: "m-3",
          trainerId: "tr-1",
          description: "Shoulder strain (right)",
          severity: "Moderate",
          status: "Active",
          injuryDate: isoDate(-7),
          recordedAt: isoNow(-10080),
          recoveryDate: null,
          treatmentNotes: "Avoid overhead press. Focus on mobility.",
        },
      ],
      productQnas: [
        {
          id: "pq-1",
          productId: "prd-1",
          question: "When should I take whey protein?",
          answer:
            "A common time is after training or as a protein snack. Follow label serving size and your trainer advice.",
          createdByName: "Karim Hassan",
          createdByRole: "Trainer",
          createdAt: isoNow(-3000),
        },
        {
          id: "pq-2",
          productId: "prd-2",
          question: "Do I need to load creatine?",
          answer:
            "Loading is optional. Many members take a small daily serving consistently. Drink enough water.",
          createdByName: "VIP Admin",
          createdByRole: "Admin",
          createdAt: isoNow(-2800),
        },
      ],
      categories: [
        {
          id: "cat-1",
          name: "Supplements",
          description: "Full-container protein, creatine, and amino products",
          isActive: true,
        },
        {
          id: "cat-2",
          name: "Beverages",
          description: "Chilled water bottles and isotonic drinks",
          isActive: true,
        },
        {
          id: "cat-3",
          name: "Accessories",
          description: "Lifting straps, belts, and shakers",
          isActive: true,
        },
      ],
      products: [
        {
          id: "prd-1",
          name: "Whey Protein 2kg",
          barcode: "PRD-001",
          categoryId: "cat-1",
          purchasePrice: 1900,
          sellingPrice: 2400,
          currentStock: 14,
          minimumStock: 5,
          isActive: true,
        },
        {
          id: "prd-2",
          name: "Creatine Monohydrate 300g",
          barcode: "PRD-002",
          categoryId: "cat-1",
          purchasePrice: 650,
          sellingPrice: 900,
          currentStock: 3,
          minimumStock: 5,
          isActive: true,
        },
        {
          id: "prd-3",
          name: "Mineral Water 2L",
          barcode: "PRD-003",
          categoryId: "cat-2",
          purchasePrice: 10,
          sellingPrice: 20,
          currentStock: 48,
          minimumStock: 12,
          isActive: true,
        },
        {
          id: "prd-4",
          name: "Lifting Straps Pro",
          barcode: "PRD-004",
          categoryId: "cat-3",
          purchasePrice: 120,
          sellingPrice: 220,
          currentStock: 18,
          minimumStock: 5,
          isActive: true,
        },
        {
          id: "prd-5",
          name: "BCAA Recovery 400g",
          barcode: "PRD-005",
          categoryId: "cat-1",
          purchasePrice: 520,
          sellingPrice: 750,
          currentStock: 2,
          minimumStock: 4,
          isActive: true,
        },
      ],
      suppliers: [
        {
          id: "sup-1",
          name: "ProFit Supplements Co.",
          phone: "01112223334",
          email: "orders@profit.example.com",
          address: "Maadi, Cairo",
          isActive: true,
        },
        {
          id: "sup-2",
          name: "GymTech Maintenance",
          phone: "01223334445",
          email: "support@gymtech.example.com",
          address: "6th of October, Giza",
          isActive: true,
        },
      ],
      stockMovements: [
        {
          id: "sm-1",
          movementDate: isoNow(-120),
          productName: "Creatine Monohydrate 300g",
          movementType: "Sale",
          quantity: -1,
          referenceNumber: "INV-2026-001",
          notes: "POS Sale",
        },
      ],
      sales: [
        {
          id: "sale-1",
          invoiceNumber: "INV-2026-001",
          saleDate: isoNow(-120),
          subTotal: 940,
          discount: 0,
          totalAmount: 940,
          paidAmount: 940,
          productName: "Creatine Monohydrate 300g x1, Water 2L x2",
          paymentMethod: "Cash",
        },
      ],
      returns: [],
      purchases: [
        {
          id: "pur-1",
          invoiceNumber: "PUR-2026-001",
          supplierName: "ProFit Supplements Co.",
          invoiceDate: isoNow(-4320),
          totalAmount: 19000,
          notes: "Monthly supplement restock",
        },
      ],
      expenses: [
        {
          id: "exp-1",
          category: "Maintenance",
          description: "Treadmill belt lubrication & cleaning supplies",
          amount: 350,
          expenseDate: isoNow(-180),
          paidTo: "GymTech Maintenance",
        },
      ],
      payroll: [
        {
          id: "pay-1",
          employeeName: "Karim Hassan",
          month: new Date().getMonth() + 1,
          year: new Date().getFullYear(),
          amount: 9500,
          paymentDate: isoNow(-1440),
        },
      ],
      cashShifts: [
        {
          id: "sh-1",
          openedBy: "admin@vipgym.com",
          openedAt: isoNow(-300),
          openingBalance: 1500,
          isClosed: false,
          actualClosingBalance: null,
        },
      ],
      inBodyRecords: [
        {
          id: "ib-1",
          memberId: "m-1",
          measurementDate: isoDate(-5),
          weight: 79.5,
          height: 178,
          bodyFatPercentage: 15.8,
          muscleMass: 37.2,
          bmi: 25.1,
          notes: "Good lean mass progression",
        },
        {
          id: "ib-2",
          memberId: "m-2",
          measurementDate: isoDate(-12),
          weight: 61.0,
          height: 165,
          bodyFatPercentage: 21.4,
          muscleMass: 25.6,
          bmi: 22.4,
          notes: "Steady conditioning baseline",
        },
      ],

      auditLogs: [
        {
          id: "al-1",
          occurredAt: isoNow(-120),
          userName: "admin@vipgym.com",
          action: "Added",
          entityName: "Sale",
          entityId: "INV-2026-001",
          summary: "Recorded fast sale (940.00 EGP)",
        },
        {
          id: "al-2",
          occurredAt: isoNow(-180),
          userName: "admin@vipgym.com",
          action: "Added",
          entityName: "Expense",
          entityId: "exp-1",
          summary: "Recorded maintenance expense (350.00 EGP)",
        },
        {
          id: "al-3",
          occurredAt: isoNow(-300),
          userName: "reception@vipgym.com",
          action: "Added",
          entityName: "Attendance",
          entityId: "att-1",
          summary: "Checked in Ahmed Tarek (VIP-1001)",
        },
      ],
    };
  }

  function load() {
    const raw = localStorage.getItem(STORE_KEY);
    let data;
    if (!raw) {
      data = createSeedData();
      save(data);
      return data;
    }
    try {
      data = JSON.parse(raw);
    } catch {
      data = createSeedData();
      save(data);
      return data;
    }
    data.deskRequests = data.deskRequests || [];
    data.injuries = data.injuries || [];
    data.attendance = data.attendance || [];
    data.subscriptions = data.subscriptions || [];
    data.trainerNotes = data.trainerNotes || [];
    data.productQnas = data.productQnas || [];
    return data;
  }

  function save(data) {
    localStorage.setItem(STORE_KEY, JSON.stringify(data));
  }

  function getSession() {
    try {
      const raw = localStorage.getItem(SESSION_KEY);
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  }

  function setSession(user) {
    if (user) {
      localStorage.setItem(SESSION_KEY, JSON.stringify(user));
    } else {
      localStorage.removeItem(SESSION_KEY);
    }
  }

  function uid(prefix) {
    return `${prefix}-${Date.now().toString(36)}-${Math.random().toString(36).slice(2, 6)}`;
  }

  function addAudit(db, action, entityName, entityId, summary) {
    const user = getSession();
    db.auditLogs.unshift({
      id: uid("al"),
      occurredAt: isoNow(0),
      userName: user ? user.email : "System",
      action,
      entityName,
      entityId: String(entityId),
      summary,
    });
    if (db.auditLogs.length > 60) db.auditLogs.length = 60;
  }

  global.VipDemoStore = {
    load,
    save,
    uid,
    isoDate,
    isoNow,
    addAudit,
    getSession,
    setSession,
    reset() {
      const seed = createSeedData();
      save(seed);
      return seed;
    },
    login(email, password) {
      const db = load();
      const normalized = (email || "").trim().toLowerCase();
      const match = db.accounts.find(
        (a) => a.email.toLowerCase() === normalized && a.password === password,
      );
      if (!match) return null;
      const sessionUser = {
        id: match.id,
        fullName: match.fullName,
        email: match.email,
        role: match.role,
        trainerId: match.trainerId || null,
        memberId: match.memberId || null,
      };
      setSession(sessionUser);
      return sessionUser;
    },
    registerMember(payload) {
      const db = load();
      const email = (payload.email || "").trim().toLowerCase();
      if (db.accounts.some((a) => a.email.toLowerCase() === email)) {
        return { error: "An account with this email already exists." };
      }
      if (db.members.some((m) => m.phone === payload.phone.trim())) {
        return { error: "A member with this phone number already exists." };
      }
      const memberId = uid("m");
      const barcode = `VIP-${1001 + db.members.length}`;
      const member = {
        id: memberId,
        fullName: payload.fullName.trim(),
        phone: payload.phone.trim(),
        email,
        birthDate: payload.birthDate || "",
        gender: payload.gender || "Male",
        address: payload.address || "",
        barcode,
        isActive: true,
        createdAt: isoNow(0),
      };
      db.members.unshift(member);
      if (payload.trainerId) {
        db.trainerAssignments.push({
          id: uid("ta"),
          memberId,
          trainerId: payload.trainerId,
          assignedAt: isoDate(0),
          isActive: true,
        });
      }
      const account = {
        id: uid("u"),
        fullName: member.fullName,
        email,
        password: payload.password,
        role: "Member",
        memberId,
      };
      db.accounts.push(account);
      addAudit(
        db,
        "Added",
        "Member",
        barcode,
        `Self-registered member ${member.fullName}`,
      );
      save(db);
      const sessionUser = {
        id: account.id,
        fullName: account.fullName,
        email: account.email,
        role: "Member",
        trainerId: null,
        memberId,
      };
      setSession(sessionUser);
      return { user: sessionUser };
    },
    logout() {
      setSession(null);
    },
  };
})(window);
