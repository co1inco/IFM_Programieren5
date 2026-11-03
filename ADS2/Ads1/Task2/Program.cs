// See https://aka.ms/new-console-template for more information

using BenchmarkDotNet.Running;
using Task2;

Console.WriteLine("Hello, World!");

BenchmarkRunner.Run<BitVectorBenchmark>();