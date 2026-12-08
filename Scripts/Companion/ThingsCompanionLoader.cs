using System;
using System.IO;
using System.Reflection;

using STS2RitsuLib.Interop;

namespace ComicChess.TheQueen;

/// <summary>
///     琐事（TheQueen.Things）联动子程序集加载器：把子程序集交给 RitsuLib 做类型发现，
///     否则琐事牌池 / 卡牌不会出现在图鉴里。Entry 只调用一句话。
/// </summary>
internal static class ThingsCompanionLoader
{
	private const string ThingsAssemblyFileName = "TheQueen.Things.dll";
	private const string ThingsInitTypeName = "TheQueen.Things.ThingsModInit";

	internal static void TryRegister()
	{
		try
		{
			var implDir = Path.GetDirectoryName(typeof(Entry).Assembly.Location);
			if (string.IsNullOrEmpty(implDir))
			{
				return;
			}

			var thingsPath = Path.Combine(implDir, ThingsAssemblyFileName);
			if (!File.Exists(thingsPath))
			{
				return;
			}

			// TheQueen.Things 依赖 TheQueen.dll，按同目录解析。
			AppDomain.CurrentDomain.AssemblyResolve += ResolveFromImplDir;
			var thingsAssembly = Assembly.LoadFrom(thingsPath);
			ModTypeDiscoveryHub.RegisterModAssembly(Entry.ModId, thingsAssembly);
			Entry.Logger.Info($"[Things] companion assembly loaded: {thingsAssembly.GetName().Name}");

			// 触发琐事侧初始化（图鉴卡池筛选项等）。
			thingsAssembly.GetType(ThingsInitTypeName)?.GetMethod("Initialize")?.Invoke(null, null);
		}
		catch (Exception ex)
		{
			Entry.Logger.Warn($"[Things] companion assembly load failed: {ex.Message}");
		}
	}

	private static Assembly? ResolveFromImplDir(object? sender, ResolveEventArgs args)
	{
		try
		{
			var implDir = Path.GetDirectoryName(typeof(Entry).Assembly.Location);
			var simpleName = new AssemblyName(args.Name).Name;
			if (implDir != null && simpleName != null)
			{
				var candidate = Path.Combine(implDir, simpleName + ".dll");
				if (File.Exists(candidate))
				{
					return Assembly.LoadFrom(candidate);
				}
			}
		}
		catch
		{
			// 解析失败交给默认逻辑。
		}

		return null;
	}
}