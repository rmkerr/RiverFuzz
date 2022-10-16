import React from 'react';
import { MemoryRouter as Router, Routes, Route } from 'react-router-dom';
import { Layout, Button } from 'antd';
import Sidebar from './components/sidebar';
import Endpoint from './components/endpoint';

import styles from './App.module.css';

const { Header, Content, Footer, Sider } = Layout;

const Hello1 = () => {
  return (
    <div>
      <h1>Hello component</h1>
      <Button type="dashed">Test Button</Button>
    </div>
  );
};

const Hello2 = () => {
  return (
    <div>
      <h1>Hello2 component</h1>
      <Button type="dashed">Test Button</Button>
      <Endpoint></Endpoint>
    </div>
  );
};

export default function App() {
  return (
<Router>
<Layout hasSider>
  <Sider width={80} className={styles.sider} theme="dark">
    <div className="logo" />
    <Sidebar></Sidebar>
  </Sider>
<Layout>
  <Content
    style={{
      margin: '24px 16px 0',
      overflow: 'initial',
    }}
  >
    
      <Routes>
        <Route path="/" element={<Hello1 />} />
        <Route path="/hello" element={<Hello2 />} />
      </Routes>
  </Content>
</Layout>
</Layout>
</Router>
  );
}