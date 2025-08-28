using System.Threading;

namespace SuperSocket.Common;

public static class TheadPoolEx
{
	public static bool ResetThreadPool(int? maxWorkingThreads, int? maxCompletionPortThreads, int? minWorkingThreads, int? minCompletionPortThreads)
	{
		if (maxWorkingThreads.HasValue || maxCompletionPortThreads.HasValue)
		{
			ThreadPool.GetMaxThreads(out var workerThreads, out var completionPortThreads);
			if (!maxWorkingThreads.HasValue)
			{
				maxWorkingThreads = workerThreads;
			}
			if (!maxCompletionPortThreads.HasValue)
			{
				maxCompletionPortThreads = completionPortThreads;
			}
			if ((maxWorkingThreads.Value != workerThreads || maxCompletionPortThreads.Value != completionPortThreads) && !ThreadPool.SetMaxThreads(maxWorkingThreads.Value, maxCompletionPortThreads.Value))
			{
				return false;
			}
		}
		if (minWorkingThreads.HasValue || minCompletionPortThreads.HasValue)
		{
			ThreadPool.GetMinThreads(out var workerThreads2, out var completionPortThreads2);
			if (!minWorkingThreads.HasValue)
			{
				minWorkingThreads = workerThreads2;
			}
			if (!minCompletionPortThreads.HasValue)
			{
				minCompletionPortThreads = completionPortThreads2;
			}
			if ((minWorkingThreads.Value != workerThreads2 || minCompletionPortThreads.Value != completionPortThreads2) && !ThreadPool.SetMinThreads(minWorkingThreads.Value, minCompletionPortThreads.Value))
			{
				return false;
			}
		}
		return true;
	}
}
