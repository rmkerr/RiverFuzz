import React from 'react'
import { MemoryRouter as Router, Routes, Route } from 'react-router-dom';
//import './App.css';

const Hello = () => {
  return (
    <div>
      <div className="Hello">
        {/* <img width="200" alt="icon" src={icon} /> */}
      </div>
      <h1>Hello component</h1>
      <div className="Hello">
        
      </div>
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