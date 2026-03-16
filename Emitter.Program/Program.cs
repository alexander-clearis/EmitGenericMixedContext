using System.Reflection;
using Emitter;

var metadataLoadContext = new MetadataLoadContext(new CoreMetadataAssemblyResolver());
var assemblyEmitContext = new AssemblyEmitContext(metadataLoadContext);

var assemblyName = new AssemblyName("TestAssembly");
assemblyName.Version = new Version(0, 0, 0, 1);

var persistedAssemblyBuilder = assemblyEmitContext.CreatePersistedAssemblyBuilder(assemblyName);
var dynamicModule = persistedAssemblyBuilder.DefineDynamicModule("TestModule");

// Emit the following class: 
//
// public class TestState : IValue
// {
//     public string value;
// }

var stateTypeBuilder = dynamicModule.DefineType("TestState", TypeAttributes.Public | TypeAttributes.Class);
var interfaceType = assemblyEmitContext.GetMlcType(typeof(Common.IState));
stateTypeBuilder.AddInterfaceImplementation(interfaceType);
stateTypeBuilder.DefineField("value", assemblyEmitContext.GetMlcType(typeof(string)), FieldAttributes.Public);

stateTypeBuilder.CreateType();


// Emit the following class 
// public class TestStateMachine : StateMachine<TestState>
// {
// 
// }

var stateMachineType = dynamicModule.DefineType("TestStateMachine", TypeAttributes.Public | TypeAttributes.Class);

var stateMlcType = assemblyEmitContext.GetMlcType(typeof(Common.StateMachine<>));
var filledGenericStateType = Type.MakeGenericSignatureType(stateMlcType, stateTypeBuilder);
stateMachineType.SetParent(filledGenericStateType);

stateMachineType.CreateType();

persistedAssemblyBuilder.Save("TestAssembly.dll");
