using System;

string password = "admin123";
string existingHash = "$2a$11$8wO7VvGvBqF3YmNZ0KZhJuLxVQp/X1oQJ0fZPXxF5KGvL9yYZWvYO";

// Generate a new hash
string newHash = BCrypt.Net.BCrypt.HashPassword(password);

Console.WriteLine("Testing BCrypt Password:");
Console.WriteLine($"Password: {password}");
Console.WriteLine($"Existing Hash: {existingHash}");
Console.WriteLine($"New Hash: {newHash}");
Console.WriteLine($"");
Console.WriteLine($"Verify with existing hash: {BCrypt.Net.BCrypt.Verify(password, existingHash)}");
Console.WriteLine($"Verify with new hash: {BCrypt.Net.BCrypt.Verify(password, newHash)}");
