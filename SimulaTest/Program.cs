ChestState currentState = ChestState.Locked;

while (true)
{
    Console.Write($"The chest is currently {currentState}. What do you want to do? ");
    string command = Console.ReadLine();

    if (currentState == ChestState.Locked && command == "unlock")
    {
        currentState = ChestState.Closed; //enumerate can be treated like a string -> like in line 5
    }
    else if (currentState == ChestState.Closed && command == "open")
    {
        currentState = ChestState.Open;
    }
    else if (currentState == ChestState.Open && command == "close")
    {
        currentState = ChestState.Closed;
    }
    else if (currentState == ChestState.Closed && command == "lock")
    {
        currentState = ChestState.Locked;
    }    
}

enum ChestState
{
    Locked,
    Closed,
    Open
}

