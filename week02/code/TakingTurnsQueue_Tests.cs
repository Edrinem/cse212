using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

#region TakingTurnsQueue Tests

[TestClass]
public class TakingTurnsQueueTests
{
    [TestMethod]
    // Scenario: Create a queue with the following people and turns: Bob (2), Tim (5), Sue (3) and
    // run until the queue is empty
    // Expected Result: Bob, Tim, Sue, Bob, Tim, Sue, Tim, Sue, Tim, Tim
    // Defect(s) Found:
    // - Finite turns were not decremented correctly.
    // - Players were removed too early or not re-enqueued properly.
    public void TestTakingTurnsQueue_FiniteRepetition()
    {
        var bob = new Person("Bob", 2);
        var tim = new Person("Tim", 5);
        var sue = new Person("Sue", 3);

        Person[] expectedResult = { bob, tim, sue, bob, tim, sue, tim, sue, tim, tim };

        var players = new TakingTurnsQueue();
        players.AddPerson(bob.Name, bob.Turns);
        players.AddPerson(tim.Name, tim.Turns);
        players.AddPerson(sue.Name, sue.Turns);

        int i = 0;
        while (players.Length > 0)
        {
            var person = players.GetNextPerson();
            Assert.AreEqual(expectedResult[i].Name, person.Name);
            i++;
        }
    }

    [TestMethod]
    // Scenario: Create a queue with Bob (2), Tim (5), Sue (3). After 5 turns add George (3).
    // Expected Result: Bob, Tim, Sue, Bob, Tim, Sue, Tim, George, Sue, Tim, George, Tim, George
    // Defect(s) Found:
    // - Adding a player midway caused incorrect queue order.
    public void TestTakingTurnsQueue_AddPlayerMidway()
    {
        var bob = new Person("Bob", 2);
        var tim = new Person("Tim", 5);
        var sue = new Person("Sue", 3);
        var george = new Person("George", 3);

        Person[] expectedResult =
        {
            bob, tim, sue, bob, tim, sue, tim, george, sue, tim, george, tim, george
        };

        var players = new TakingTurnsQueue();
        players.AddPerson(bob.Name, bob.Turns);
        players.AddPerson(tim.Name, tim.Turns);
        players.AddPerson(sue.Name, sue.Turns);

        int i = 0;
        for (; i < 5; i++)
        {
            var person = players.GetNextPerson();
            Assert.AreEqual(expectedResult[i].Name, person.Name);
        }

        players.AddPerson(george.Name, george.Turns);

        while (players.Length > 0)
        {
            var person = players.GetNextPerson();
            Assert.AreEqual(expectedResult[i].Name, person.Name);
            i++;
        }
    }

    [TestMethod]
    // Scenario: Bob (2), Tim (Forever), Sue (3)
    // Expected Result: Bob, Tim, Sue, Bob, Tim, Sue, Tim, Sue, Tim, Tim
    // Defect(s) Found:
    // - Zero turns incorrectly modified instead of treated as infinite.
    public void TestTakingTurnsQueue_ForeverZero()
    {
        var bob = new Person("Bob", 2);
        var tim = new Person("Tim", 0);
        var sue = new Person("Sue", 3);

        Person[] expectedResult =
        {
            bob, tim, sue, bob, tim, sue, tim, sue, tim, tim
        };

        var players = new TakingTurnsQueue();
        players.AddPerson(bob.Name, bob.Turns);
        players.AddPerson(tim.Name, tim.Turns);
        players.AddPerson(sue.Name, sue.Turns);

        for (int i = 0; i < 10; i++)
        {
            var person = players.GetNextPerson();
            Assert.AreEqual(expectedResult[i].Name, person.Name);
        }

        var infinitePerson = players.GetNextPerson();
        Assert.AreEqual(0, infinitePerson.Turns);
    }

    [TestMethod]
    // Scenario: Tim (Forever), Sue (3)
    // Expected Result: Tim, Sue, Tim, Sue, Tim, Sue, Tim, Tim, Tim, Tim
    // Defect(s) Found:
    // - Negative turns were not handled as infinite.
    public void TestTakingTurnsQueue_ForeverNegative()
    {
        var tim = new Person("Tim", -3);
        var sue = new Person("Sue", 3);

        Person[] expectedResult =
        {
            tim, sue, tim, sue, tim, sue, tim, tim, tim, tim
        };

        var players = new TakingTurnsQueue();
        players.AddPerson(tim.Name, tim.Turns);
        players.AddPerson(sue.Name, sue.Turns);

        for (int i = 0; i < 10; i++)
        {
            var person = players.GetNextPerson();
            Assert.AreEqual(expectedResult[i].Name, person.Name);
        }

        var infinitePerson = players.GetNextPerson();
        Assert.AreEqual(-3, infinitePerson.Turns);
    }

    [TestMethod]
    // Scenario: Get next person from empty queue
    // Expected Result: InvalidOperationException with correct message
    // Defect(s) Found:
    // - Exception was missing or incorrect.
    public void TestTakingTurnsQueue_Empty()
    {
        var players = new TakingTurnsQueue();

        try
        {
            players.GetNextPerson();
            Assert.Fail();
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("No one in the queue.", e.Message);
        }
    }
}

#endregion

#region TakingTurnsQueue Implementation

public class TakingTurnsQueue
{
    private readonly Queue<Person> _queue = new();

    public int Length => _queue.Count;

    public void AddPerson(string name, int turns)
    {
        _queue.Enqueue(new Person(name, turns));
    }

    public Person GetNextPerson()
    {
        if (_queue.Count == 0)
            throw new InvalidOperationException("No one in the queue.");

        var person = _queue.Dequeue();

        if (person.Turns <= 0)
        {
            _queue.Enqueue(person);
        }
        else if (person.Turns > 1)
        {
            person.Turns--;
            _queue.Enqueue(person);
        }

        return person;
    }
}

public class Person
{
    public string Name { get; }
    public int Turns { get; set; }

    public Person(string name, int turns)
    {
        Name = name;
        Turns = turns;
    }
}

#endregion

#region PriorityQueue Tests

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Enqueue items with different priorities
    // Expected Result: Highest priority item dequeued first
    // Defect(s) Found:
    // - Highest priority was not selected.
    public void TestPriorityQueue_HighestPriority()
    {
        var pq = new PriorityQueue<string>();
        pq.Enqueue("Low", 1);
        pq.Enqueue("Medium", 5);
        pq.Enqueue("High", 10);

        Assert.AreEqual("High", pq.Dequeue());
    }

    [TestMethod]
    // Scenario: Enqueue items with same priority
    // Expected Result: FIFO order preserved
    // Defect(s) Found:
    // - FIFO order was violated.
    public void TestPriorityQueue_FIFO()
    {
        var pq = new PriorityQueue<string>();
        pq.Enqueue("First", 5);
        pq.Enqueue("Second", 5);
        pq.Enqueue("Third", 1);

        Assert.AreEqual("First", pq.Dequeue());
    }

    [TestMethod]
    // Scenario: Dequeue from empty queue
    // Expected Result: InvalidOperationException with correct message
    // Defect(s) Found:
    // - Incorrect exception behavior.
    public void TestPriorityQueue_Empty()
    {
        var pq = new PriorityQueue<int>();

        try
        {
            pq.Dequeue();
            Assert.Fail();
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message);
        }
    }
}

#endregion

#region PriorityQueue Implementation

public class PriorityQueue<T>
{
    private readonly List<(T Value, int Priority)> _items = new();

    public void Enqueue(T value, int priority)
    {
        _items.Add((value, priority));
    }

    public T Dequeue()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("The queue is empty.");

        int bestIndex = 0;
        for (int i = 1; i < _items.Count; i++)
        {
            if (_items[i].Priority > _items[bestIndex].Priority)
                bestIndex = i;
        }

        var value = _items[bestIndex].Value;
        _items.RemoveAt(bestIndex);
        return value;
    }
}

#endregion
