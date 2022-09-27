import React, { useState } from 'react';
import { MemoryRouter as Router, Routes, Route, Link } from 'react-router-dom';
import { Button, Menu } from 'antd';
import { AppstoreOutlined, MailOutlined, SettingOutlined } from '@ant-design/icons';
import './app.module.css'

const items = [
  {
    label: (
      <Link to="/">Hello1</Link>
    ),
    icon: <SettingOutlined />,
    key: 'hello1',
  },
  {
    label: (
      <Link to="/hello">Hello2</Link>
    ),
    icon: <SettingOutlined />,
    key: 'hello2',
  },
];

const Hello1 = () => {
  const [current, setCurrent] = useState('mail');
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
  const [current, setCurrent] = useState('mail');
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
  const [current, setCurrent] = useState('mail');
  return (
    <Router>
      <Menu selectedKeys={[current]} mode="horizontal" items={items} />
      <Routes>
        <Route path="/" element={<Hello1 />} />
        <Route path="/hello" element={<Hello2 />} />
      </Routes>
    </Router>
  );
}