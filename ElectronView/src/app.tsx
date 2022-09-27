import React from 'react';
import { MemoryRouter as Router, Routes, Route } from 'react-router-dom';
import { Layout, Button } from 'antd';
import './app.module.css'
import Sidebar from './components/sidebar';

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
    </div>
  );
};

export default function App() {
  return (
<Router>
<Layout hasSider>
  <Sider theme='light'
    style={{
      overflow: 'auto',
      height: '100vh',
      position: 'fixed',
      left: 0,
      top: 0,
      bottom: 0,
    }}
  >
    <div className="logo" />
    <Sidebar></Sidebar>
  </Sider>
<Layout
  style={{
    marginLeft: 200,
  }}
>
  <Header
    style={{
      padding: 0,
    }}
  />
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
  <Footer>
  </Footer>
</Layout>
</Layout>
</Router>
  );
}