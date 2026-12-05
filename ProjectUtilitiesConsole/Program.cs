using Microsoft.IdentityModel.Tokens;
using Spectre.Console;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        AnsiConsole.Write(new FigletText("Utilities Console").LeftJustified().Color(Color.Orange3));

        var opcion = Menu();

        switch (opcion)
        {
            case "Encriptar":
                while (true)
                {
                    Rule("[red]Encriptar[/]");
                    AnsiConsole.Write(new Markup("[bold yellow]Escriba o pegue los [red]ids a encriptar:[/][/]\n"));
                    List<string> idsToEncrypt = new List<string>();
                    while (true)
                    {
                        var lectura = Console.ReadLine();
                        if (lectura == "") { break; }
                        idsToEncrypt.Add(lectura);
                    }

                    var idsEncrypted = EncryptIds(idsToEncrypt);

                    var tableEncrypted = new Table() { Border = TableBorder.Double, Title = new TableTitle("Resultados") };
                    tableEncrypted.AddColumn(new TableColumn("Id").Centered());
                    tableEncrypted.AddColumn(new TableColumn("Encriptado").Centered());

                    foreach (var id in idsEncrypted)
                    {
                        var keyValidation = id.Key == "" ? $"[bold red]{id.Key.ToString()}[/]" : $"[bold green]{id.Key.ToString()}[/]";
                        var valueValidation = id.Key == "" ? $"[bold red]{id.Value.ToString()}[/]" : $"[bold green]{id.Value.ToString()}[/]";
                        tableEncrypted.AddRow(valueValidation, keyValidation);
                    }

                    AnsiConsole.Write(tableEncrypted);
                }
                break;

            case "Desencriptar":
                while (true)
                {
                    Rule("[red]Desencriptar[/]");
                    AnsiConsole.Write(new Markup("[bold yellow]Escriba los [red]ids a desencriptar:[/][/]\n"));
                    List<string> idsToDecrypt = new List<string>();

                    while (true)
                    {
                        var lectura = Console.ReadLine();
                        if (lectura == "") { break; }
                        idsToDecrypt.Add(lectura);
                    }

                    var idsDecrypted = DecryptIds(idsToDecrypt);

                    var tableDecrypted = new Table() { Border = TableBorder.Double, Title = new TableTitle("Resultados") };
                    tableDecrypted.AddColumn(new TableColumn("Encriptado").Centered());
                    tableDecrypted.AddColumn(new TableColumn("Id").Centered());

                    foreach (var id in idsDecrypted)
                    {
                        var keyValidation = id.Key == 0 ? $"[bold red]{id.Key.ToString()}[/]" : $"[bold green]{id.Key.ToString()}[/]";
                        var valueValidation = id.Key == 0 ? $"[bold red]{id.Value.ToString()}[/]" : $"[bold green]{id.Value.ToString()}[/]";
                        tableDecrypted.AddRow(valueValidation, keyValidation);
                    }

                    AnsiConsole.Write(tableDecrypted);

                }
                break;
            case "Generar JWTToken [yellow]In development[/]":
                AnsiConsole.Write(new Markup("[bold yellow]In development[/]\n"));
                AnsiConsole.Markup("[bold yellow]El siguiente es un JWTToken generado con la siguiente informacion[/]\n");
                var jwtToken = GenerateToken();
                AnsiConsole.Write(jwtToken);
                // here be called the method to read the JWTToken and get the information from it, but this is in development
                AnsiConsole.Markup("\n[bold yellow]userid: xxxxxx[/]\n");
                AnsiConsole.Markup("[bold yellow]Name: uxxxxxx[/]\n");
                AnsiConsole.Markup("[bold yellow]Expiracion: uxxxxxx[/]\n");
                AnsiConsole.Markup("[bold green]JWTToken Generado: [/]\n");
                break;
            case "Leer JWTToken [red]Unavailable[/]":
                AnsiConsole.Write(new Markup("[bold red]Unavailable - In development[/]\n"));
                AnsiConsole.Write(new Markup("[bold yellow]Introduzca el JWTToken sin el 'Bearer' (en caso de traerlo)[/]\n"));
                AnsiConsole.Write(new Markup("[bold green]Informacion obtenida del JWTToken[/]\n"));
                AnsiConsole.Write(new Markup("[bold green]userId: [/]\n"));
                AnsiConsole.Write(new Markup("[bold green]Name: [/]\n"));
                AnsiConsole.Write(new Markup("[bold green]Expiracion: [/]\n"));
                break;

            default:
                break;
        }

    }

    public static List<KeyValuePair<int, string>> DecryptIds(List<string> idsToDecrypt)
    {
        Security.Security security = new Security.Security();
        List<KeyValuePair<int, string>> decryptedValues = new List<KeyValuePair<int, string>>();
        foreach (var idToDecrypt in idsToDecrypt)
        {
            decryptedValues.Add(new KeyValuePair<int, string>(security.DecrypID(idToDecrypt), idToDecrypt));
        }
        return decryptedValues;
    }

    public static List<KeyValuePair<string, string>> EncryptIds(List<string> idsToEncrypt)
    {
        Security.Security security = new Security.Security();
        List<KeyValuePair<string, string>> encryptedValues = new List<KeyValuePair<string, string>>();
        foreach (var idToDecrypt in idsToEncrypt)
        {
            encryptedValues.Add(new KeyValuePair<string, string>(security.Encryp(idToDecrypt), idToDecrypt));
        }
        return encryptedValues;
    }

    public static string Menu()
    {
        var option = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
        .Title("Que desea hacer?")
        .PageSize(10)
        .MoreChoicesText("[grey](Mueva arriba o abajo el selector para ver mas opciones)[/]")
        .AddChoices(new[] {
            "Desencriptar",
            "Encriptar",
            "Generar JWTToken [yellow]In development[/]",
            "Leer JWTToken [red]Unavailable[/]"
        }));

        return option;
    }

    public static void Rule(string message)
    {
        var rule = new Rule(message);
        rule.LeftJustified().RuleStyle(Style.Parse("blue"));
        AnsiConsole.Write(rule);
    }

    public static string GenerateToken()
    {
        try
        {
            Security.Security security = new Security.Security();
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("e1aYeUBoSf8j1OJzOkLA7J4qhmzBrTivCWQ5V+vBAhs="));
            var SigningCredential = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            int tokenExpirationMinutes = 480;
            var Claims = new ClaimsIdentity();

            Claims.AddClaim(new Claim("name", "ZUÑIGA, BRYAN"));
            Claims.AddClaim(new Claim("userid", "1245"));

            var TokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = Claims,
                Expires = DateTime.UtcNow.AddMinutes(tokenExpirationMinutes),
                SigningCredentials = SigningCredential
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenConfig = tokenHandler.CreateToken(TokenDescriptor);

            string tokenCreated = tokenHandler.WriteToken(tokenConfig);

            return tokenCreated;
        }
        catch (Exception) { throw; }
    }
}