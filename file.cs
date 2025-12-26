using System;
using System.Collections.Generic;

namespace PocketGoogle;

public class Indexer : IIndexer
{
    private readonly Dictionary<string, HashSet<int>> wordToDocuments = new();
    private readonly Dictionary<string, List<int>> wordPositions = new();
    private readonly Dictionary<int, string> documents = new();
    private static readonly HashSet<char> separators = new()
    { 
        ' ', '.', ',', '!', '?', ':', '-', '\r', '\n' 
    };

    public void Add(int id, string text)
    {
        if (documents.ContainsKey(id))
        {
            Remove(id);
        }

        documents[id] = text;
        var position = 0;

        while (position < text.Length)
        {
            while (position < text.Length && separators.Contains(text[position]))
            {
                position++;
            }

            if (position >= text.Length) break;

            var start = position;
            while (position < text.Length && !separators.Contains(text[position]))
            {
                position++;
            }

            var word = text.Substring(start, position - start);
            
            if (!wordToDocuments.TryGetValue(word, out var docSet))
            {
                docSet = new HashSet<int>();
                wordToDocuments[word] = docSet;
            }
            docSet.Add(id);
            
            var key = id + "|" + word;
            if (!wordPositions.TryGetValue(key, out var positions))
            {
                positions = new List<int>();
                wordPositions[key] = positions;
            }
            positions.Add(start);
        }
    }

    public List<int> GetIds(string word)
    {
        if (wordToDocuments.TryGetValue(word, out var docSet))
        {
            var result = new List<int>(docSet.Count);
            foreach (var id in docSet)
            {
                result.Add(id);
            }
            return result;
        }
        return new List<int>();
    }

    public List<int> GetPositions(int id, string word)
    {
        var key = id + "|" + word;
        if (wordPositions.TryGetValue(key, out var positions))
        {
            return new List<int>(positions);
        }
        return new List<int>();
    }

    public void Remove(int id)
    {
        if (!documents.TryGetValue(id, out var text))
        {
            return;
        }

        documents.Remove(id);
        var position = 0;
        var wordsToRemove = new List<string>();

        while (position < text.Length)
        {
            while (position < text.Length && separators.Contains(text[position]))
            {
                position++;
            }

            if (position >= text.Length) break;

            var start = position;
            while (position < text.Length && !separators.Contains(text[position]))
            {
                position++;
            }

            var word = text.Substring(start, position - start);
            wordsToRemove.Add(word);
        }

        foreach (var word in wordsToRemove)
        {
            if (wordToDocuments.TryGetValue(word, out var docSet))
            {
                docSet.Remove(id);
                if (docSet.Count == 0)
                {
                    wordToDocuments.Remove(word);
                }
            }

            var key = id + "|" + word;
            wordPositions.Remove(key);
        }
    }
}
