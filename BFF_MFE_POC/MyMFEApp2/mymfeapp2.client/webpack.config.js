const { shareAll, withModuleFederationPlugin } = require('@angular-architects/module-federation/webpack');

module.exports = withModuleFederationPlugin({

  name: 'mymfeapp2.client',

  exposes: {
    //'./Component': './src/app/app.component.ts',
    './CustomerModule': './src/app/customer/customer.module.ts'
  },

  shared: {
    ...shareAll({ singleton: true, strictVersion: true, requiredVersion: 'auto' }),
  },

});
