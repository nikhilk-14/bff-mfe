const { shareAll, withModuleFederationPlugin } = require('@angular-architects/module-federation/webpack');

module.exports = withModuleFederationPlugin({

  remotes: {
    //"mfe1": "http://localhost:3000/remoteEntry.js",
    //"mymfeapp1.client": "https://localhost:4201/remoteEntry.js"
    "mymfeapp1.client": "https://app-mfe1-eyd2gcdfgnhjh0ak.eastus-01.azurewebsites.net/remoteEntry.js",
    "mymfeapp2.client": "https://app-mfe2-hdgbaud7gpg6hsb7.eastus-01.azurewebsites.net/remoteEntry.js",
    "mymfeapp3.client": "https://app-mfe3-hrgyhzedd4h5ewej.eastus-01.azurewebsites.net/remoteEntry.js"
  },

  shared: {
    ...shareAll({ singleton: true, strictVersion: true, requiredVersion: 'auto' }),
  }
});
