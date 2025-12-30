using Newtonsoft.Json;
using RemotelyOS7.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client
{
    public class SystemSetting
    {
        public const string SettingPath = "./Settings/SystemSetting.json";

        public SystemSetting()
        {
            //SecretKey = new SecretKey();
            ServerSetting = new Server();
        }

        public Server ServerSetting { get; }

        //public SecretKey SecretKey { get; }

        //private int origin;
        //public int Origin
        //{
        //    get => origin;
        //    set => RaiseAndSetIfChanged(ref origin, value);
        //}
        public int ScreenHeight { get; set; } = 200;
        public int ScreenWidth { get; set; } = 300;
        public int ScreenInterval { get; set; } = 2000;
        public int UnActiveTime { get; set; } = 5;

        public bool ScreenCarousel { get; set; } = true;

        public int ScreenCarouselInterval { get; set; } = 3000;

        //public List<string> ShowGroup { get; set; } = new List<string>();

        public bool Save()
        {
            if (!Directory.Exists("./Settings/"))
                Directory.CreateDirectory("./Settings/");
            File.WriteAllText(SystemSetting.SettingPath, JsonConvert.SerializeObject(this));
            return true;
        }
    }

    //public class SecretKey : PropertyChangedNotice
    //{
    //    private string? sentKey;
    //    private string? recvKey;

    //    public string? SentKey
    //    {
    //        get => sentKey;
    //        set => RaiseAndSetIfChanged(ref sentKey, value);
    //    }

    //    //public string? RecvKey
    //    //{
    //    //    get => recvKey;
    //    //    set => RaiseAndSetIfChanged(ref recvKey, value);
    //    //}

    //    public string GetSentKey()
    //    {
    //        //return SentKey.Substring(0, 24);
    //        return "123456789012345678901234";
    //    }

    //    public string GetSentVI()
    //    {
    //        //return SentKey.Substring(24, 8);
    //        return "12345678";
    //    }

    //    public string GetRecvKey()
    //    {
    //        //return SentKey.Substring(32, 24);
    //        return "123456789012345678901234";
    //    }

    //    public string GetRecvVI()
    //    {
    //        var code = ClientHelper.GetLocalMachineCode();
    //        //return code.Substring(0, 8);
    //        return "12345678";
    //    }
    //}

    public class Server : PropertyChangedBase
    {
        private int serverPort = 1523;
        private string serverHost = "127.0.0.1";
        private string account = "root";
        private string password = "123456";
        //private string? toEmail;
        //private string? recvProtocol;

        //private int recvPort;

        public int ServerPort
        {
            get => serverPort;
            set => RaiseAndSetIfChanged(ref serverPort, value);
        }

        public string ServerHost
        {
            get => serverHost;
            set => RaiseAndSetIfChanged(ref serverHost, value);
        }
        public string? Account
        {
            get => account;
            set => RaiseAndSetIfChanged(ref account, value);
        }

        public string? Password
        {
            get => password;
            set => RaiseAndSetIfChanged(ref password, value);
        }

        //public string? ToEmail
        //{
        //    get => toEmail;
        //    set => RaiseAndSetIfChanged(ref toEmail, value);
        //}

        //public string? RecvServer
        //{
        //    get => recvProtocol;
        //    set => RaiseAndSetIfChanged(ref recvProtocol, value);
        //}

        //public int RecvPort
        //{
        //    get => recvPort;
        //    set => RaiseAndSetIfChanged(ref recvPort, value);
        //}
    }
}
