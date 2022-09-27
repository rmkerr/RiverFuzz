import React from 'react'
import { MemoryRouter as Router, Routes, Route } from 'react-router-dom';
import { Button } from 'antd';
//import './App.css';

const Hello = () => {
  return (
    <div>
      <div className="Hello">
        {/* <img width="200" alt="icon" src={icon} /> */}
      </div>
      <h1>Hello component</h1>
      <Button type="dashed">Test Button</Button>
    </div>
  );
};

export default function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<Hello />} />
      </Routes>
    </Router>
  );
}