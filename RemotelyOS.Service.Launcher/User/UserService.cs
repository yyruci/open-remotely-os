using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RemotelyOS7.Core;
using System.Collections.Generic;

namespace RemotelyOS.Service.Launcher.Authorization;

public class UserService
{
    public static List<User> Users { get; private set; } = new List<User>();
    static UserService()
    {
        var f = $"./{file}";
        if (File.Exists(f))
        {
            Users = JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(f))!;
            foreach (var user in Users)
            {
                Console.WriteLine(user);
#if DEBUG
                user.expired = DateTime.Now.AddDays(30);
#endif
            }
        }
        else
        {
            Users.Add(new User
            {
                user = "root",
                passwd = "123456",
                group = "main",
                origin = 1,
                expired = DateTime.Now.AddYears(30)
            });
            Users.Add(new User
            {
                user = "client",
                passwd = "123456",
                group = "main",
                origin = 2,
                expired = DateTime.Now.AddYears(30)
            });
        }
        var fileWatcher = new FileSystemWatcher();
        fileWatcher.Path = "./";
        fileWatcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName;
        fileWatcher.Changed += OnChanged;
        fileWatcher.Created += OnChanged;
        fileWatcher.Deleted += OnChanged;
        fileWatcher.EnableRaisingEvents = true;
    }

    private static void OnChanged(object sender, FileSystemEventArgs e)
    {
        if (Path.GetFileName(e.FullPath).Equals(file, StringComparison.OrdinalIgnoreCase))
        {
            var f = $"./{file}";
            try
            {
                Users = JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(f))!;
                foreach (var user in Users)
                {
                    Console.WriteLine(user);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取权限文件出错:{ex.Message}");
            }
        }
    }
    private const string file = "user.json";

    public User? GetCurrentUser(string user, string pwd, int origin)
    {
        return Users.FirstOrDefault(c => c.user == user && c.passwd == pwd && c.origin == origin);
    }
    public bool IsGroupSame(Store client, Store slave)
    {
        var store = client;
        if (!store.TryGetValue("group", out var group))
        {
            return false;
        }

        var target = slave;
        if (!target.TryGetValue("group", out var targetGroup))
        {
            return false;
        }

        return group.Split(",", StringSplitOptions.RemoveEmptyEntries).Contains(targetGroup);
    }
    public class User
    {
        public string user { get; set; }

        public string passwd { get; set; }

        public string group { get; set; }

        /// <summary>
        /// 1=主控端，2=从端
        /// </summary>
        public int origin { get; set; }

        public DateTime expired { get; set; }

        public override string ToString()
        {
            return $"加载用户 {user} - {passwd} - {group} - {origin} - {expired}";
        }
    }
}