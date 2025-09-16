
using System;
using System.Collections.Concurrent;
using FormulaOne.ChatService.Models;

namespace FormulaOne.ChatService.DataService
{
    public class SharedDb
    {
        // Initialize here
        private readonly ConcurrentDictionary<string, UserConnection> connections 
            = new ConcurrentDictionary<string, UserConnection>();

        public ConcurrentDictionary<string, UserConnection> Connections => connections;
    }
}
