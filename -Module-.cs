internal class _003CModule_003E
{
	public static string wmwAxPYhuHm(string P_0, int P_1)
	{
		char[] array = new char[P_0.Length];
		for (int i = 0; i < P_0.Length; i++)
		{
			array[i] = (char)(P_0[i] ^ P_1);
		}
		return new string(array);
	}
}
