string[] myTasks =
{
    "School: Finish C# Project",
    "Work: Team Meeting",
    "School: Study for Quiz",
    "Home: Clean Kitchen",
    "Work: Send invoice"

};

Console.WriteLine($"--- Organized To-Do List ---");
for (int i = 0; i < myTasks.Length; i++)
{
    string category = myTasks[i].Split(':')[0];
    switch (category)
    {
        case "School":
            Console.WriteLine($"[ACADEMIC] {myTasks[i]}");
            break;
        case "Work":
            Console.WriteLine($"[OFFICE]   {myTasks[i]}");
            break;
        case "Home":
            Console.WriteLine($"[PERSONAL] {myTasks[i]}");
            break;
        default:
            Console.WriteLine($"[OTHER]    {myTasks[i]}");
            break;
    }
}    

