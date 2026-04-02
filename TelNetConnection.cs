using System;
using Windows.Networking;
using Windows.Storage.Streams;
using Windows.Networking.Sockets;
using Windows.Foundation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Ive
{

    public abstract class TelNetConnection<T> : IDisposable
    {        
        public event TypedEventHandler<TelNetConnection<T>, bool> ONLINE;        
        private StreamSocket s;
        private DataWriter dw;
        private Queue<T> TBuffer =new Queue<T>();
        private char[] curs = new char[1024];
        private int curPos=0;
        public bool error = true;

        protected abstract T ProcessLine(string l);
        protected abstract void basicAutomatio(T msg);

        public void Connect(string host,string port)
        {
            error = false;
            s = new StreamSocket();
            IAsyncAction a = s.ConnectAsync(new HostName(host), port);    
            a.Completed += Connected;                             
        }

        public void Dispose()
        {
            s.Dispose();
        }

        private void Connected(IAsyncAction asyncInfo, AsyncStatus asyncStatus)
        {            
            if (asyncStatus == AsyncStatus.Error) error = true;
            if (asyncStatus == AsyncStatus.Completed)
            {
                dw = new DataWriter(s.OutputStream);
                Windows.Storage.Streams.Buffer buf = new Windows.Storage.Streams.Buffer(1280);                        
                IAsyncOperationWithProgress<IBuffer,uint> o = s.InputStream.ReadAsync(buf, 6, InputStreamOptions.None);
                o.Completed += dataok;                
                ONLINE(this, true);                
            }
        }

        private void dataok(IAsyncOperationWithProgress<IBuffer, uint> oo, AsyncStatus asyncStatus)
        {
            if (asyncStatus == AsyncStatus.Error) error = true;
            if (asyncStatus == AsyncStatus.Completed)
            {                                               
                IBuffer buf = oo.GetResults();
                if (buf.Length > 0)
                {
                    DataReader dr = DataReader.FromBuffer(buf);
                    uint c = buf.Length;
                    while (c > 0)
                    {
                        byte bb = dr.ReadByte();
                        c--;
                        if ((byte)bb == 0x0D || (byte)bb == 0x0A)
                        {
                            if ((byte)bb == 0x0D) if (curPos > 0)
                                {
                                    T msg = ProcessLine(new string(curs, 0, curPos));
                                    basicAutomatio(msg);
                                    TBuffer.Enqueue(msg);
                                }
                            if ((byte)bb == 0x0A) curPos = 0;                            
                        }
                        else
                        {
                            if (curPos >= 1024) throw new Exception("lineooone");
                            curs[curPos] = TELNETtextEncoding.EncodeSingleByte(bb);
                            curPos++;                            
                        }                        
                    }
                }
                IAsyncOperationWithProgress<IBuffer, uint> o = s.InputStream.ReadAsync(buf, 6, InputStreamOptions.None);
                o.Completed += dataok;
            }
        }

        public void WriteLine(string ll)
        {
            if (dw != null)
            {
                foreach (char c in ll) dw.WriteByte(TELNETtextEncoding.DecodeSingleChar(c));
                dw.WriteByte(TELNETtextEncoding.DecodeSingleChar('\r'));
                dw.WriteByte(TELNETtextEncoding.DecodeSingleChar('\n'));
            }
        }

        public async Task trasmit()
        {
            if (dw != null)
            {
                await dw.StoreAsync();
                await dw.FlushAsync();
                await s.OutputStream.FlushAsync();
            }
        }

        public int lines { get { return TBuffer.Count; } }
        public T ReadLine(){ return TBuffer.Dequeue();}

        void IDisposable.Dispose()
        {
            if(dw!=null)dw.Dispose();
            if(s!=null)s.Dispose();
        }
    }

    public interface IRCAutomationHandle
    {
        void PRIVMSG(IRCConnection cc,string txt);
        void NOTICE(IRCConnection cc,string txt);
        void STATUS(IRCConnection cc,string txt);
        void WELCOME(IRCConnection cc);
        void RPL_NAMREPLY(IRCConnection cc,string[] names);
    }

    public class IRCAutomation
    {
        Random rr = new Random();        
        private IRCConnection cc;

        public IRCAutomation(IRCConnection con)
        {
            cc = con;
            con.ONLINE += con_ONLINE;
        }

        void con_ONLINE(TelNetConnection<IRCmsg> sender, bool args)
        {
            cc.Local_nick = cc.name + ((int)(rr.NextDouble() * 10000)).ToString("00000");            
            cc.WriteLine("NICK " + cc.Local_nick );
            cc.WriteLine("USER " + cc.Local_nick + " irc.freenode.net irc.freenode.net : dock terror");
            cc.trasmit();
        }

        public void Automation(IRCAutomationHandle h)
        {            
            while(cc.lines>0)
            {
                IRCmsg msg = cc.ReadLine();
                cc.remote_nick = msg.user;
                switch (msg.cmd)
                {
                    case "001":                        
                        h.WELCOME(cc);   
                        break;
                    case "433":
                        cc.Local_nick = cc.name + ((int)(rr.NextDouble() * 10000)).ToString("00000");                                                
                        cc.WriteLine("NICK " + cc.Local_nick );
                        cc.WriteLine("USER " + cc.Local_nick + " irc.freenode.net irc.freenode.net : dock terror");
                        cc.trasmit();
                        break;
                    case "372": h.STATUS(cc,msg.param[0]); break;
                    case "PRIVMSG": h.PRIVMSG(cc, msg.param[0]); break;
                    case "NOTICE": h.NOTICE(cc, msg.param[0]); break;
                    case "353": h.RPL_NAMREPLY(cc, msg.param[0].Split(' ')); break;
                    case "JOIN": h.STATUS(cc, "JOIN " + msg.user + "|" + msg.param[0]); break;
                    case "QUIT": h.STATUS(cc, "QUIT " + msg.user + "|" + msg.param[0]); break;
                }
            }
        }
    }


    public struct IRCmsg
    {
        public string cmd;
        public string user;
        public List<string> param;
    };


    public class IRCConnection : TelNetConnection<IRCmsg>
    {
        public string name;
        public string Local_nick;
        public string remote_nick;
        public IRCAutomation Auto;

        public IRCConnection()
        {
            Auto = new IRCAutomation(this);
        }

        public void Connect(string nick)
        {
            name = nick;
            Connect("irc.freenode.net", "6667");
        }

        protected override void basicAutomatio(IRCmsg msg)
        {
            switch (msg.cmd)
            {
                case "PING":
                    WriteLine("PONG " + msg.param);
                    trasmit();
                    break;
            }
        }


        protected override IRCmsg ProcessLine(string lll)
        {

            IRCmsg msg = new IRCmsg();

            msg.user = string.Empty;
            msg.cmd = string.Empty;
            msg.param = new List<string>();            

            int cmd = 0;
            if (lll[0] == ':')
            {
                cmd = lll.IndexOf(' ');
                msg.user = lll.Substring(0, cmd);
                cmd++;
            }
            int par = lll.IndexOf(' ', cmd);
            if (par > 0)
            {
                msg.cmd = lll.Substring(cmd, (par - cmd));
                par++;
                int f = par;
                int ff;
                while ((ff = lll.IndexOf(':', f)) > f)
                {
                    f = ff;
                }
                if (f > par)
                {
                    msg.param.Add(lll.Substring(f));
                    f--;
                    string[] ppp = lll.Substring(par, (f - par)).Split(' ');
                    foreach (string ss in ppp) msg.param.Add(ss);
                }
                else
                {
                    string[] ppp = lll.Substring(par).Split(' ');
                    foreach (string ss in ppp) msg.param.Add(ss);
                }
            }
            else
            {
                msg.cmd = lll.Substring(cmd);
            }

            return msg;
        }        
    }
}
