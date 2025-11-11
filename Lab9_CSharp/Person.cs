
namespace Lab9_CSharp
{
    internal class Person
    {
        static async Task Main()
        {
            //Person2 person = new ("Diana");
            //Fruit apple = new()
            //{ Name = "apple",
            //        Quantity = 5};
            //string json = JsonConvert.SerializeObject( apple );
            //Console.WriteLine($"JSON: {json}");
            //var deserialized =
            //    JsonConvert.DeserializeObject<Fruit>(json);
            //Console.WriteLine($"{deserialized.Name} {deserialized.Quantity}");

            //Console.WriteLine("Введите URL");
            //string? url = Console.ReadLine();
            //if (!string.IsNullOrWhiteSpace(url))
            //{
            //    try {
            //        HttpClient client = new();
            //        string html = await client.GetStringAsync(url);
            //        HtmlDocument doc = new();
            //        doc.LoadHtml(html);
            //        var titleNode = doc.DocumentNode.SelectSingleNode("//title");
            //        if(titleNode != null)
            //        {
            //            Console.WriteLine($"Заголовок стсраницы: {titleNode.InnerText}");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Заголовок странницы не найден");
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine(ex.Message);
            //    }

            //}
            //else { Console.WriteLine("URL отсутсвует "); }
        }
    }
    public class Fruit
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
    }
}
