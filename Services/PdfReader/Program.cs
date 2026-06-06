using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
using Microsoft.Extensions.Configuration;

List<string> Gasoline = [];
List<string> Toll = [];
List<string> Phones = [];
List<string> PaymentCar = [];
List<string> Insurance = [];
List<string> Maintenance = [];
List<string> Fixes = [];
List<string> Entertaiment = [];
var tollText = "";

var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory + "../../../")
                .AddJsonFile("appsettings.json").Build();

var filesDirectory = config.GetSection("FilesSettings").Value;

string[] statements = Directory.GetFiles(filesDirectory!+"/", "eStmt*.pdf");

foreach (string name in statements)
{
    //Console.WriteLine(name);


using var pdf = PdfDocument.Open(name);

foreach (var page in pdf.GetPages())
{
    if (page.Number >= 3 && page.Number <= 6)
    {
        // Either extract based on order in the underlying document with newlines and spaces.
        var text = ContentOrderTextExtractor.GetText(page);
        if (text.Contains("subtractions"))
        {
            var rows = text.Split("\n");

            foreach (var fila in rows)
            {
                // if (fila[..1] == "-")
                // {
                //     tollText += fila;
                //     // var toll = (tollText.Substring(0, 8), tollText.Substring(9, tollText.LastIndexOf("-") - 9), tollText.Substring(tollText.LastIndexOf("-") + 1, 5));
                //     // Toll.Add(toll.ToString());
                // }
                // else
                // {
                    tollText += fila;
                // }

                if (tollText.Contains("CIRCLE") || tollText.Contains("RACE ") || tollText.Contains("EXXON "))
                {
                    // var Gas = (fila.Substring(0, 8), fila.Substring(9, fila.LastIndexOf("-") - 9), fila.Substring(fila.LastIndexOf("-") + 1, 5));
                    // Gasoline.Add(Gas.ToString());
                    CreateNewRow(tollText, "CIRCLE");
                }
                else if (tollText.Contains("SIMPLEMOBILE"))
                {
                    CreateNewRow(tollText, "SIMPLEMOBILE");
                }
                else if (tollText.Contains("SUNPASS"))
                {
                    CreateNewRow(tollText, "SUNPASS");
                   
                //     if (fila.Substring(0, 1) != "-"){
                //     if(fila.Substring(fila.Length - 6,1) == "-"){
                //     Console.WriteLine(fila);
                    
                //     }else
                //     {
                //         tollText = fila;
                //     }
                    
                //     }else
                //     {
                //        tollText += fila;
                //        var toll = (tollText.Substring(0, 8), tollText.Substring(9, tollText.LastIndexOf("-") - 9), tollText.Substring(tollText.LastIndexOf("-") + 1, 5));
                //        Toll.Add(toll.ToString());
                //         Console.WriteLine(fila);
                //     }
  
                }
               
                else
                {
                   tollText = ""; 
                }
             
            }
          

            // Or based on grouping letters into words.
            var otherText = string.Join(" ", page.GetWords());

            // Or the raw text of the page's content stream.
            var rawText = page.Text;

            //Console.WriteLine(text);
        }

        } 
}

 }           // for (int i = 0; i < Gasoline.Count; i++)
            // {
            //     Console.WriteLine(Gasoline[i]);
            // }

            // for (int j = 0; j < Toll.Count; j++)
            // {
            //    Console.WriteLine(Toll[j]);
            // }
            PrintResult(Gasoline);
            PrintResult(Toll);
            PrintResult(Phones);

            // for (int p = 0; p < Phones.Count; p++)
            // {
            //    Console.WriteLine(Phones[p]);
            // }


 void CreateNewRow( string NewRow, string ColumName, string? RowText ="")
        {
            
          if (NewRow[..1] != "-")
          {
              if(NewRow.Substring(NewRow.Length - 6,1) == "-")
                {
                   // Call Insert New Row
                   // Console.WriteLine(NewRow);
                    InsertNewRow(NewRow, ColumName);
                }
                else
                {
                  tollText  = NewRow;
                }
                    
          }
          else
          {
                       RowText += NewRow;
                     //  var toll = (RowText.Substring(0, 8), RowText.Substring(9, RowText.LastIndexOf("-") - 9), RowText.Substring(RowText.LastIndexOf("-") + 1, 5));
                       //Toll.Add(toll.ToString());
                      
                       // Call Insert New Row
                    //Console.WriteLine(RowText);
                    InsertNewRow(RowText, ColumName);
          }
  
                  
        }


void InsertNewRow(string rowToInsert, string ColumName)
{
    switch (ColumName)
    {
        case "CIRCLE" :
        {
            var Gas = (rowToInsert.Substring(0, 8), rowToInsert.Substring(9, rowToInsert.LastIndexOf("-") - 9), rowToInsert.Substring(rowToInsert.LastIndexOf("-") + 1, 5));
             Gasoline.Add(Gas.ToString());
              tollText = "";
            break;
        }
        case "SUNPASS":
                var toll = (rowToInsert.Substring(0, 8), rowToInsert.Substring(9, rowToInsert.LastIndexOf("-") - 9), rowToInsert.Substring(rowToInsert.LastIndexOf("-") + 1, 5));
                Toll.Add(toll.ToString());
                 tollText = "";
                break;
        case "SIMPLEMOBILE":
        var phone = (rowToInsert[..8], rowToInsert[9..rowToInsert.LastIndexOf("-")], rowToInsert.Substring(rowToInsert.LastIndexOf("-") + 1, 5));
        Phones.Add(phone.ToString());
        tollText = "";
           break;
        default:
           break;
    }
}

void PrintResult(List<string> result)
{
     for (int p = 0; p < result.Count; p++)
            {
               Console.WriteLine(result[p]);
            }
}