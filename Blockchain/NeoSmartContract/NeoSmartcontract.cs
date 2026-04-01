using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Neo.SmartContract.Framework;
using Neo.SmartContract.Framework.Services.Neo;

namespace Blockchain.NeoSmartContract
{
    //https://docs.microsoft.com/en-us/archive/msdn-magazine/2019/november/blockchain-programming-smart-contracts-in-csharp
    class NeoSmartcontract : SmartContract
    {
        // Represents the owner of this contract, which is a fixed address
        public static readonly byte[] Owner = "ATrzHaicmhRj15C3Vv6e6gLfLqhSD2PtTr".ToScriptHash();
        // A constant factor number
        private const ulong factor = 100000000;
        // Key is totalSupply and value is 100000000
        //Storage.Put(Storage.CurrentContext, "totalSupply", 100000000);
        public static bool Main(byte[] signature)
        {
            if (Runtime.Trigger == TriggerType.Verification)
            {
                if (/*condition A (ex)*/true)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }
        public static Object Main(string operation, params object[] args)
        {
            if (Runtime.Trigger == TriggerType.Verification)
            {
                if (/*Condition A*/true /*canc*/)
                    return true;
                else
                    return false;
            }
            else if (Runtime.Trigger == TriggerType.Application)
            {
                if (operation == "FunctionA") return FunctionA(args);
                else
                    return false;
            }
            else
                return false;
        }
        // There is a smart contract entry point and redirected from main method
        public static bool FunctionA(params object[] args)
        {
            return false; //canc
            // Some code 
        }
    }
    public class HelloWorld : SmartContract
    {
        private const string test_str = "Hello World";
        public static String Main(string operation, object[] args)
        {
            Storage.Put("Hello", "World");
            return test_str;
        }
        // In your terminal window, create an empty directory called HelloWorld.Change to that directory and invoke the dotnet new new-contract command.
        // This will create a NEO smart contract that writes Hello World to blockchain storage.
        // If you wish, you can create a Visual Basic smart contract by adding -lang VB to the command prior to execution.
        // You can immediately build the smart contract via the dotnet build command. The result should look something like Figure 4.

        //$ dotnet build
        //Microsoft(R) Build Engine version 16.2.32702+c4012a063 for .NET Core
        //Copyright(C) Microsoft Corporation.All rights reserved.

        // Restore completed in 294.77 ms for /home/jdevados/Source/HelloWorld/HelloWorld.csproj.
        // HelloWorld -> /home/jdevados/Source/HelloWorld/bin/Debug/netstandard2.0/HelloWorld.dll
        // HelloWorld -> /home/jdevados/Source/HelloWorld/bin/Debug/netstandard2.0/publish/

        // Neo.Compiler.MSIL console app v2.4.1.1

        // Find entrypoint:System.Void HelloWorld::Main()
        // convert succ
        // gen debug succ

        // gen md succ
        // gen abi succ

        // write:HelloWorld.avm
        // write:HelloWorld.debug.json
        // write:HelloWorld.abi.json
        // SUCC
    }

    public class Domain : SmartContract
    {
        public static object Main(string operation, params object[] args)
        {
            if (Runtime.Trigger == TriggerType.Application)
            {
                switch (operation)
                {
                    case "query":
                        return Query((string)args[0]);
                    case "register":
                        return Register((string)args[0], (byte[])args[1]);
                    case "delete":
                        return Delete((string)args[0]);
                    default:
                        return false;
                }
            }else return false;
        }
        private static byte[] Query(string domain)
        {
            return Storage.Get(Storage.CurrentContext, domain);
        }
        private static bool Register(string domain, byte[] owner)
        {
            // Check if  the owner is the same as the one who invoke the contract
            if (!Runtime.CheckWitness(owner)) return false;
            byte[] value = Storage.Get(Storage.CurrentContext, domain);
            if (value != null) return false;
            Storage.Put(Storage.CurrentContext, domain, owner);
            return true;
        }
        private static bool Delete(string domain)
        {
            new NotImplementedException("");
            return false; //canc
            // To do 
        }
    }
}