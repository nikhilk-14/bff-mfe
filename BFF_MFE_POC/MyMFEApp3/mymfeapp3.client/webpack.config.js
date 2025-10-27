const { shareAll, withModuleFederationPlugin } = require('@angular-architects/module-federation/webpack');

module.exports = withModuleFederationPlugin({

  name: 'mymfeapp3.client',

  exposes: {
    //'./Component': './src/app/app.component.ts',
    './EmployeeModule': './src/app/employee/employee.module.ts'
  },

  shared: {
    ...shareAll({ singleton: true, strictVersion: true, requiredVersion: 'auto' }),
  },

});
