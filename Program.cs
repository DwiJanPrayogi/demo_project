using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using RulesEngine;
using RulesEngine.Models;
using System;
using System.Collections.Generic;
using System.Dynamic;

public class OrderContext
{
    public string name { get; set; }
    public string email { get; set; }
    public string creditHistory { get; set; }
    public string country { get; set; }
    public int loyaltyFactor { get; set; }
    public int totalPurchasesToDate { get; set; }
}

class Program
{
    static async Task Main(string[] args)
    {
        // Define rule in JSON format
        string jsonRules = File.ReadAllText("rules.json");

        //var converter = new ExpandoObjectConverter();
        //var basicInfo = "{\"name\": \"Dishant\",\"email\": \"abc@xyz.com\",\"creditHistory\": \"good\",\"country\": \"canada\",\"loyaltyFactor\": 3,\"totalPurchasesToDate\": 10000}";

        //dynamic input1 = JsonConvert.DeserializeObject<ExpandoObject>(basicInfo, converter);


        var injectWorkflow = new Workflow
        {
            WorkflowName = "inputWorkflowReference",
            WorkflowsToInject = new List<string> { "inputWorkflow" }
        };

        var injectWorkflowStr = JsonConvert.SerializeObject(injectWorkflow);

        // Initialize the RulesEngine
        // var workflows = Newtonsoft.Json.JsonConvert.DeserializeObject<Workflow[]>(jsonRules);
        var rulesEngine = new RulesEngine.RulesEngine(new string[] { jsonRules, injectWorkflowStr }, null);

        //Console.WriteLine("Enter username:");
        //string userName = Console.ReadLine();

        // Prepare data context
        var orderContext = new OrderContext
        {
            name = "Dishant",
            email = "abc@xyz.com",
            creditHistory = "good",
            country = "canada",
            loyaltyFactor = 4,
            totalPurchasesToDate = 10000
        };

        var inputs = new[] { new RuleParameter("order", orderContext) };

        List<RuleResultTree> result1 = await rulesEngine.ExecuteAllRulesAsync("inputWorkflow", inputs);

        result1.ForEach(result =>
        {
            Console.WriteLine(result.Rule.RuleName);
            Console.WriteLine(result.ToString());
            Console.WriteLine(result.IsSuccess);
            Console.WriteLine(result.ExceptionMessage.ToString());
        });
        // Handle the result
        string b = "success";
    }
}

