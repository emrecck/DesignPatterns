using System;
using System.Collections.Generic;
using System.Text;

namespace DecoratorDesignPattern
{
    public class CompletionResponse
    {
        public string Content { get; set; }
        public int TokensUsed { get; set; }
        public bool IsFromCache { get; set; }
        public int AttemptCount { get; set; }
    }
}
