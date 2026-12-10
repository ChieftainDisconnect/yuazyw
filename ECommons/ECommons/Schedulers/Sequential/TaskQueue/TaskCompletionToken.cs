// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿using System;

namespace ECommons.Schedulers.Sequential.TaskQueue;

public partial class SequentialTaskQueue
{
    public class TaskCompletionToken<T> : TaskCompletionToken
    {
        public T Result { get; internal set; }
        public Exception Exception { get; internal set; }
    }
}