using LINQtest.Clinic;
using LINQtest.Library;
using LINQtest.Shop;
using LINQtest.University;

using LibraryContext library = new LibraryContext();
using ShopContext shop = new ShopContext();
using UniversityContext university = new UniversityContext();
using ClinicContext clinic = new ClinicContext();

// Library
Console.WriteLine(library.authors.ToList().Count);
Console.WriteLine(library.books.ToList().Count);
Console.WriteLine(library.loans.ToList().Count);

// Shop
Console.WriteLine(shop.customers.ToList().Count);
Console.WriteLine(shop.products.ToList().Count);
Console.WriteLine(shop.orders.ToList().Count);
Console.WriteLine(shop.order_items.ToList().Count);

// University
Console.WriteLine(university.students.ToList().Count);
Console.WriteLine(university.courses.ToList().Count);
Console.WriteLine(university.enrollments.ToList().Count);

// Clinic
Console.WriteLine(clinic.doctors.ToList().Count);
Console.WriteLine(clinic.patients.ToList().Count);
Console.WriteLine(clinic.appointments.ToList().Count);
