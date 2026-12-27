
The filed [bug is here](https://github.com/microsoft/VSExtensibility/issues/592)

After watching [Matteo's presentation](https://www.youtube.com/watch?v=Jw_iT2owK_E) and looking into the [code samples](https://github.com/microsoft/VSExtensibility/tree/main/New_Extensibility_Model/Samples/ExtensionWithTraditionalComponents)(and this [composite example](https://github.com/microsoft/VSExtensibility/tree/main/New_Extensibility_Model/Samples/CompositeExtension)), I created this basic hybrid visual studio extension example which has both InProc and OutProc components. 

This is a very basic solution which one dotnet framework 472 project and one net 10 project, each having their own [entry points.](https://learn.microsoft.com/en-us/dotnet/api/microsoft.visualstudio.extensibility.extension)

Then I added tool windows to each of the two projects.

![Add Tool window](images/49_50_AddNewItem.png)

I built the solution and pressed F5 to launch the experimental instance. From the Extensions menu, I see sub menus for both of the tool windows

![Extension Menu](images/50_50_ToolWindowCommands.png)

I click In-Proc Command and In proc tool window launches as expected.

![In proc tool window](images/51_50_InProcToolWindow.png)

Then I click the second command to launch Out of proc tool window. This time, the out of proc tool window launches, but shows an exception

![Out of proc tool window](images/52_50_OutProcToolWindow.png)

I have pasted the exception details in the end.

Next, I close the experimental instance, and launch it again the same way by pressing F5.

This time around, I click the Out of proc command first. This launches the Out of proc tool window correctly. Then I click the in proc command. Now the in proc window shows up, but with exception. 

So in summary whichever tool window is launched second, is not showing up with exception. So the tool windows by themselves are working correctly. The problem seems to be deeper, or am I missing something?

I have added the ActivityLog.xml file mentioned below.

```txt
An exception was encountered while constructing the content of this frame.  This information is also logged in "C:\Users\koppviv\AppData\Roaming\Microsoft\VisualStudio\18.0_dc7eb96cExp\ActivityLog.xml".

Exception details:
StreamJsonRpc.RemoteInvocationException: Unregistered tool window 'HybridToolWindow.VSixInProc.InProcToolWindow'. (Parameter 'identifier') ---> System.ArgumentException: Unregistered tool window 'HybridToolWindow.VSixInProc.InProcToolWindow'.
Parameter name: identifier
   at Microsoft.VisualStudio.Extensibility.ToolWindows.Implementation.ToolWindowProvider.GetToolWindow(String identifier)
   at Microsoft.VisualStudio.Extensibility.ToolWindows.Implementation.ToolWindowProvider.CreateToolWindowAsync(String identifier, CancellationToken cancellationToken)
   --- End of inner exception stack trace ---
   at StreamJsonRpc.JsonRpc.<InvokeCoreAsync>d__192.MoveNext()
--- End of stack trace from previous location where exception was thrown ---
   at System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw()
   at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)
   at StreamJsonRpc.JsonRpc.<InvokeCoreAsync>d__182`1.MoveNext()
--- End of stack trace from previous location where exception was thrown ---
   at System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw()
   at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)
   at Microsoft.VisualStudio.Platform.WindowManagement.RemoteToolWindow.<GetContentAsync>d__61.MoveNext()
--- End of stack trace from previous location where exception was thrown ---
   at System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw()
   at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)
   at Microsoft.VisualStudio.Platform.WindowManagement.WindowFrame.<<ConstructContent>g__ConstructContentFromRemoteAsync|247_0>d.MoveNext()
--- End of stack trace from previous location where exception was thrown ---
   at System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw()
   at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)
   at Microsoft.VisualStudio.Platform.WindowManagement.WindowFrame.<>c__DisplayClass247_0.<<ConstructContent>b__2>d.MoveNext()
RPC server exception:
System.ArgumentException: Unregistered tool window 'HybridToolWindow.VSixInProc.InProcToolWindow'.
Parameter name: identifier
      at Microsoft.VisualStudio.Extensibility.ToolWindows.Implementation.ToolWindowProvider.GetToolWindow(String identifier)
      at Microsoft.VisualStudio.Extensibility.ToolWindows.Implementation.ToolWindowProvider.CreateToolWindowAsync(String identifier, CancellationToken cancellationToken)
```






