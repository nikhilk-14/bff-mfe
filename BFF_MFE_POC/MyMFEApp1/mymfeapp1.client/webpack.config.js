const { shareAll, withModuleFederationPlugin } = require('@angular-architects/module-federation/webpack');

module.exports = withModuleFederationPlugin({

  name: 'mymfeapp1.client',

  exposes: {
    //'./Component': './src/app/app.component.ts',
    './ProductModule': './src/app/product/product.module.ts'
  },

  shared: {
    ...shareAll({ singleton: true, strictVersion: true, requiredVersion: 'auto' }),
  }
});
