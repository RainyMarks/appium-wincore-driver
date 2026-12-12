// Starts a Wincore session with the capabilities from appium/appium-wincore-driver#179,
// waits for the WebView2 page, then prints the contexts the driver sees.
import {execFileSync} from 'node:child_process';

import {remote} from 'webdriverio';

const port = Number(process.env.DEVTOOLS_PORT);
const driver = await remote({
  hostname: '127.0.0.1',
  port: 4723,
  path: '/',
  logLevel: 'warn',
  capabilities: {
    platformName: 'Windows',
    'appium:automationName': 'Wincore',
    'appium:app': process.env.APP,
    'appium:webviewEnabled': true,
    'appium:webviewDevtoolsPort': port,
    'appium:ms:waitForAppLaunch': 30,
  },
});

try {
  await new Promise((resolve) => setTimeout(resolve, 15000));
  const contexts = await driver.execute('mobile: getContexts', [{}]);
  console.log('mobile: getContexts ->', JSON.stringify(contexts));
  execFileSync(
    'pwsh',
    [
      '-NoProfile',
      '-File',
      'scripts/diag.ps1',
      '-Port',
      String(port),
      '-Label',
      'B: launched by the Wincore driver',
      // Appium started before WV2_REPORT_DIR was set, so Wv2Host writes next to its exe.
      '-ReportDir',
      'out',
    ],
    {stdio: 'inherit'},
  );
} finally {
  await driver.deleteSession();
}
