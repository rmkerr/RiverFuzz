import React, { useState } from 'react';
import { MemoryRouter as Router, Routes, Route, Link } from 'react-router-dom';
import { Button, Menu } from 'antd';
import { AppstoreOutlined, MailOutlined, SettingOutlined } from '@ant-design/icons';
import './app.module.css'
import Sidebar from './components/sidebar';

const Hello1 = () => {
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

const Hello2 = () => {
  return (
    <div>
      <div className="Hello">
        {/* <img width="200" alt="icon" src={icon} /> */}
      </div>
      <h1>Hello2 component</h1>
      <Button type="dashed">Test Button</Button>
    </div>
  );
};

export default function App() {
  return (
    <Router>
      <Sidebar></Sidebar>
      <Routes>
        <Route path="/" element={<Hello1 />} />
        <Route path="/hello" element={<Hello2 />} />
      </Routes>
    </Router>
  );
}