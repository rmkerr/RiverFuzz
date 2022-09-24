import * as React from 'react';
import * as ReactDOM from 'react-dom/client';

const container = document.getElementById('app');
const root = ReactDOM.createRoot(container!); // createRoot(container!) if you use TypeScript
root.render(<h2>Hello from React!</h2>);