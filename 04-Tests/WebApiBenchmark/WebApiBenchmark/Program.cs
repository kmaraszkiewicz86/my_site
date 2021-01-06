using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using WebApiBenchmark.Runners;

namespace WebApiBenchmark
{
    class Program
    {
        static void Main(string[] args)
        {
            BenchmarkRunner.Run<BasicDataRunner>();
            BenchmarkRunner.Run<ResumeRunner>();
        }
    }
}
