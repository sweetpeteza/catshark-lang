using CatShark.CSRepl;

string username = Environment.UserName;

Console.WriteLine($"Hello {username}! This is the CatShark programming language!");
Console.WriteLine("Feel free to type in commands");

Repl.Start(Console.Out);
